# Findings

One row per finding. Details are at the Evidence link.

| ID | Kind | Title | Locations | Evidence | Reviewer | Status | Challenge | Disposition | Task |
|----|------|-------|-----------|----------|----------|--------|-----------|-------------|------|
| RR-core-01 | Violation | Every published 2.1.0 beta contains a Debug assembly | source/Directory.Build.props:20; tests/Directory.Build.props:33; tools/dev-cli/endpoints/workflow-command.cs:128-138 | boundaries/core/opus-234d4b99.md#RR-core-01 | claude-opus-5-6 / 234d4b99-2874-4ff2-affb-6314eb72aced | open | | | |
| RR-core-02 | Opportunity | No org code calls the scope extensions (deletion) | source/timewarp-builder/scope-extensions.cs:18-45; tests/scope-extensions.also.cs; tests/scope-extensions.apply.cs; tests/scope-extensions.let.cs; tests/scope-extensions.run.cs; tests/i-nested-builder.done.cs:59-72 | boundaries/core/opus-234d4b99.md#RR-core-02 | claude-opus-5-6 / 234d4b99-2874-4ff2-affb-6314eb72aced | open | | | |
| RR-core-03 | Opportunity | Nothing uses the two interfaces as types (evidence gap) | source/timewarp-builder/i-builder.cs:15-18; source/timewarp-builder/i-nested-builder.cs:16-19 | boundaries/core/opus-234d4b99.md#RR-core-03 | claude-opus-5-6 / 234d4b99-2874-4ff2-affb-6314eb72aced | open | | | |
| RR-core-04 | Opportunity | An async delegate is accepted and its task is dropped | source/timewarp-builder/scope-extensions.cs:20,27,40; readme.md | boundaries/core/opus-234d4b99.md#RR-core-04 | claude-opus-5-6 / 234d4b99-2874-4ff2-affb-6314eb72aced | open | | | |
| RR-core-05 | Violation | Apply loses changes made to a struct (constructed) | source/timewarp-builder/scope-extensions.cs:27-32 | boundaries/core/opus-234d4b99.md#RR-core-05 | claude-opus-5-6 / 234d4b99-2874-4ff2-affb-6314eb72aced | open | | | |
| RR-core-06 | Opportunity | The nested-builder example does not work in current Nuru (stale Design, drift) | source/timewarp-builder/i-nested-builder.cs:10-11; readme.md | boundaries/core/opus-234d4b99.md#RR-core-06 | claude-opus-5-6 / 234d4b99-2874-4ff2-affb-6314eb72aced | open | | | |
| RR-core-07 | Opportunity | CI builds do not set ContinuousIntegrationBuild | source/Directory.Build.props:23-28 | boundaries/core/opus-234d4b99.md#RR-core-07 | claude-opus-5-6 / 234d4b99-2874-4ff2-affb-6314eb72aced | open | | | |
| RR-core-08 | Opportunity | Settings repeat a default or a parent value (deletion) | source/timewarp-builder/global-usings.cs:5; tests/Directory.Build.props:21,23; source/timewarp-builder/timewarp-builder.csproj:11-12; source/Directory.Build.props:19 | boundaries/core/opus-234d4b99.md#RR-core-08 | claude-opus-5-6 / 234d4b99-2874-4ff2-affb-6314eb72aced | open | | | |
