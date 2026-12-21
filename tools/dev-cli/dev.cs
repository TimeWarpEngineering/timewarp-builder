#!/usr/bin/env -S dotnet --
#region Purpose
// Entry point for the dev CLI.
#endregion
#region Design
// Thin wrapper around TimeWarp.Nuru. Shared endpoints (clean, self-install,
// check-version, release) come from TimeWarp.Nuru.DevCli and require the DI
// registrations below (NURU050 names any that are missing). Repo commands:
// build, test, pack, format, verify-samples, and workflow.
// Run as a runfile with `dotnet run --file tools/dev-cli/dev.cs -- <command>`, or as the AOT
// binary `./bin/dev <command>`. Bootstrap: run the runfile with `self-install`, then
// `direnv allow`, then `dev --help`.
#endregion

NuruApp nuruApp = NuruApp.CreateBuilder()
  .WithName("dev")
  .WithDescription("Development CLI for timewarp-builder")
  .UseTelemetry(nuruTelemetryOptions => nuruTelemetryOptions.ServiceName = "timewarp-builder-dev")
  .ConfigureServices(serviceCollection =>
  {
    serviceCollection.AddSingleton<IRepoCleanService, RepoCleanService>();
    serviceCollection.AddSingleton<NuGetVersionService>();
    serviceCollection.AddSingleton<IRepoConfigService, RepoConfigService>();
    serviceCollection.AddSingleton<IPackableProjectService, PackableProjectService>();
  })
  .DiscoverEndpoints()
  .Build();

return await nuruApp.RunAsync(args);
