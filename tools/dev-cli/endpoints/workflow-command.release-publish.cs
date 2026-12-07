#region Purpose
// Locates the successful CI ciRunSummary, downloads its Packages runArtifact, and pushes that set to nuget.org.
#endregion
#region Design
// pull_request runs are not candidates. A push ciRunSummary is preferred over a release ciRunSummary
// at the same commit. The download directory is cleared first so a leftover nupkg
// cannot pass the package-set check. Push uses --skip-duplicate so a resumed ciRunSummary
// is idempotent at the HTTP layer.
#endregion

namespace DevCli.Commands;

internal sealed partial class WorkflowCommand
{
  internal sealed partial class Handler
  {
    private async Task<LocateRunOutcome> LocateCiRunAsync()
    {
      CommandOutput headCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", "HEAD")
        .WithNoValidation()
        .CaptureAsync(CancellationToken);

      if (headCommandOutput.ExitCode != 0)
      {
        throw new InvalidOperationException($"Could not determine HEAD commit: {headCommandOutput.Stderr.Trim()}");
      }

      string headSha = headCommandOutput.Stdout.Trim();

      CommandOutput runListCommandOutput;
      try
      {
        runListCommandOutput = await Gh.Run().List()
          .WithWorkflow("workflow.yml")
          .WithCommit(headSha)
          .WithStatus("success")
          .WithJson("databaseId", "event", "headSha", "createdAt")
          .WithNoValidation()
          .CaptureAsync(CancellationToken);
      }
      catch (System.ComponentModel.Win32Exception)
      {
        return new LocateRunOutcome(LocateRunStatus.GhUnavailable, headSha, [], null);
      }

      if (runListCommandOutput.ExitCode != 0)
      {
        return new LocateRunOutcome(LocateRunStatus.GhFailed, headSha, [], runListCommandOutput.Stderr.Trim());
      }

      List<CiRunSummary>? runs = JsonSerializer.Deserialize(runListCommandOutput.Stdout, DevCliJsonContext.Default.ListCiRunSummary);
      IReadOnlyList<CiRunSummary> candidateRuns = CiRunPromotion.OrderCandidateRuns(runs ?? [], headSha);

      return candidateRuns.Count == 0
        ? new LocateRunOutcome(LocateRunStatus.NoMatchingRun, headSha, [], null)
        : new LocateRunOutcome(LocateRunStatus.Found, headSha, candidateRuns, null);
    }

    private async Task<DownloadArtifactOutcome> DownloadPackagesArtifactAsync(string repoRoot, IReadOnlyList<CiRunSummary> candidateRuns)
    {
      string artifactsDir = Path.Combine(repoRoot, "artifacts", "packages");
      List<ExpiredArtifactEncounter> expiredEncounters = [];

      foreach (CiRunSummary ciRunSummary in candidateRuns)
      {
        CommandOutput artifactsCommandOutput = await Gh.Api($"repos/{{owner}}/{{repo}}/actions/runs/{ciRunSummary.DatabaseId}/artifacts")
          .WithNoValidation()
          .CaptureAsync(CancellationToken);

        if (artifactsCommandOutput.ExitCode != 0)
        {
          throw new InvalidOperationException($"Failed to list artifacts for run {ciRunSummary.DatabaseId}: {artifactsCommandOutput.Stderr.Trim()}");
        }

        RunArtifactListResponse? runArtifactListResponse = JsonSerializer.Deserialize(artifactsCommandOutput.Stdout, DevCliJsonContext.Default.RunArtifactListResponse);
        PackagesArtifactOutcome packagesArtifactOutcome = CiRunPromotion.SelectPackagesArtifact(runArtifactListResponse?.Artifacts ?? []);

        if (packagesArtifactOutcome.PackagesArtifactStatus == PackagesArtifactStatus.Expired)
        {
          expiredEncounters.Add(new ExpiredArtifactEncounter(ciRunSummary.DatabaseId, ciRunSummary.Event, packagesArtifactOutcome.ExpiredNames));
          continue;
        }

        if (packagesArtifactOutcome.PackagesArtifactStatus == PackagesArtifactStatus.NoneMatching)
        {
          continue;
        }

        RunArtifact runArtifact = packagesArtifactOutcome.RunArtifact!;

        if (Directory.Exists(artifactsDir))
        {
          Directory.Delete(artifactsDir, recursive: true);
        }

        Directory.CreateDirectory(artifactsDir);

        Terminal.WriteLine($"Downloading artifact '{runArtifact.Name}' from run {ciRunSummary.DatabaseId} ({ciRunSummary.Event})...");

        int exitCode = await Gh.Run().Download(ciRunSummary.DatabaseId.ToString(CultureInfo.InvariantCulture))
          .WithName(runArtifact.Name)
          .WithDirectory(artifactsDir)
          .WithWorkingDirectory(repoRoot)
          .WithNoValidation()
          .RunAsync(CancellationToken);

        if (exitCode != 0)
        {
          throw new InvalidOperationException($"Failed to download artifact '{runArtifact.Name}' from run {ciRunSummary.DatabaseId}.");
        }

        return new DownloadArtifactOutcome(DownloadArtifactStatus.Downloaded, ciRunSummary, runArtifact.Name, expiredEncounters);
      }

      return new DownloadArtifactOutcome(DownloadArtifactStatus.Exhausted, null, null, expiredEncounters);
    }

    private async Task PushPackagesAsync
    (
      string repoRoot,
      IReadOnlyList<PackableProject> projects,
      string version,
      string apiKey
    )
    {
      foreach (PackableProject packableProject in projects)
      {
        string nupkgPath = Path.Combine(repoRoot, "artifacts", "packages", $"{packableProject.PackageId}.{version}.nupkg");
        if (!File.Exists(nupkgPath))
        {
          throw new FileNotFoundException($"Package not found: {nupkgPath}");
        }

        Terminal.WriteLine($"Pushing {packableProject.PackageId}.{version}.nupkg to NuGet.org...");

        int exitCode = await DotNet.NuGet()
          .WithWorkingDirectory(repoRoot)
          .Push(nupkgPath)
          .WithSource(NuGetOrgSource)
          .WithApiKey(apiKey)
          .WithSkipDuplicate()
          .WithNoValidation()
          .RunAsync(CancellationToken);

        if (exitCode != 0)
        {
          throw new InvalidOperationException($"Failed to push {packableProject.PackageId} to NuGet.org.");
        }
      }

      Terminal.WriteLine("\nPackages pushed to NuGet.org.");
    }

    private enum LocateRunStatus
    {
      Found,
      GhUnavailable,
      GhFailed,
      NoMatchingRun
    }

    private sealed record LocateRunOutcome(LocateRunStatus LocateRunStatus, string HeadSha, IReadOnlyList<CiRunSummary> CandidateRuns, string? Detail);

    private enum DownloadArtifactStatus
    {
      Downloaded,
      Exhausted
    }

    private sealed record DownloadArtifactOutcome(DownloadArtifactStatus DownloadArtifactStatus, CiRunSummary? CiRunSummary, string? ArtifactName, IReadOnlyList<ExpiredArtifactEncounter> ExpiredEncounters);

    private sealed record ExpiredArtifactEncounter(long RunId, string Event, IReadOnlyList<string> ArtifactNames);
  }
}
