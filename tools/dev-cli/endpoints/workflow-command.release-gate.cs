#region Purpose
// Release gate: tag pin and the master ancestor check.
#endregion
#region Design
// Tag assertion runs only when GITHUB_EVENT_NAME is release (see the release
// pipeline). Tag pin still applies when the event is not release: a break-glass
// or local release has no triggering ref tag. The commit must be an ancestor of
// origin/master, or of local master when origin/master is absent.
#endregion

namespace DevCli.Commands;

internal sealed partial class WorkflowCommand
{
  internal sealed partial class Handler
  {
    private static string ShortSha(string? sha) =>
      string.IsNullOrEmpty(sha) ? "(unknown)" : sha.Length > 7 ? sha[..7] : sha;

    private async Task<TagPinOutcome> CheckTagPinAsync(string version)
    {
      string tag = $"v{version}";

      CommandOutput verifyCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", "-q", "--verify", $"refs/tags/{tag}")
        .WithNoValidation()
        .CaptureAsync(CancellationToken);

      if (verifyCommandOutput.ExitCode != 0)
      {
        if (!string.IsNullOrWhiteSpace(verifyCommandOutput.Stderr))
        {
          return new TagPinOutcome(TagPinStatus.GitError, null, null, verifyCommandOutput.Stderr.Trim());
        }

        return new TagPinOutcome(TagPinStatus.NoTag, null, null, null);
      }

      CommandOutput tagCommitCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", $"{tag}^{{commit}}")
        .WithNoValidation()
        .CaptureAsync(CancellationToken);

      if (tagCommitCommandOutput.ExitCode != 0)
      {
        return new TagPinOutcome(TagPinStatus.GitError, null, null, tagCommitCommandOutput.Stderr.Trim());
      }

      CommandOutput headCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", "HEAD")
        .WithNoValidation()
        .CaptureAsync(CancellationToken);

      if (headCommandOutput.ExitCode != 0)
      {
        return new TagPinOutcome(TagPinStatus.GitError, null, null, headCommandOutput.Stderr.Trim());
      }

      string tagCommit = tagCommitCommandOutput.Stdout.Trim();
      string headCommit = headCommandOutput.Stdout.Trim();

      return string.Equals(tagCommit, headCommit, StringComparison.Ordinal)
        ? new TagPinOutcome(TagPinStatus.Match, tagCommit, headCommit, null)
        : new TagPinOutcome(TagPinStatus.Mismatch, tagCommit, headCommit, null);
    }

    private async Task<AncestorCheckOutcome> CheckHeadAncestorOfMasterAsync()
    {
      string masterRef = "origin/master";

      CommandOutput verifyCommandOutput = await Shell.Builder("git")
        .WithArguments("rev-parse", "--verify", "origin/master")
        .WithNoValidation()
        .CaptureAsync(CancellationToken);

      if (verifyCommandOutput.ExitCode != 0)
      {
        masterRef = "master";

        CommandOutput fallbackVerifyCommandOutput = await Shell.Builder("git")
          .WithArguments("rev-parse", "--verify", "master")
          .WithNoValidation()
          .CaptureAsync(CancellationToken);

        if (fallbackVerifyCommandOutput.ExitCode != 0)
        {
          return new AncestorCheckOutcome(AncestorCheckStatus.MasterUnresolvable, null);
        }

        Terminal.WriteLine("origin/master not found; using local master.");
      }

      CommandOutput ancestorCommandOutput = await Shell.Builder("git")
        .WithArguments("merge-base", "--is-ancestor", "HEAD", masterRef)
        .WithNoValidation()
        .CaptureAsync(CancellationToken);

      if (ancestorCommandOutput.ExitCode == 0)
      {
        return new AncestorCheckOutcome(AncestorCheckStatus.Ancestor, null);
      }

      if (ancestorCommandOutput.ExitCode == 1)
      {
        return new AncestorCheckOutcome(AncestorCheckStatus.NotAncestor, null);
      }

      return new AncestorCheckOutcome(AncestorCheckStatus.GitError, ancestorCommandOutput.Stderr.Trim());
    }

    private enum AncestorCheckStatus
    {
      Ancestor,
      NotAncestor,
      MasterUnresolvable,
      GitError
    }

    private sealed record AncestorCheckOutcome(AncestorCheckStatus AncestorCheckStatus, string? Detail);

    private enum TagPinStatus
    {
      NoTag,
      Match,
      Mismatch,
      GitError
    }

    private sealed record TagPinOutcome(TagPinStatus TagPinStatus, string? TagCommit, string? HeadCommit, string? Detail);
  }
}
