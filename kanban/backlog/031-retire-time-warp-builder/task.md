# Retire TimeWarp.Builder

## Description

The package holds two small interfaces and four extension methods. Nobody uses the extension methods, and nothing takes a builder as one of the interfaces. Nuru, Ramani and Terminal stop using the package in tasks of their own. When their new versions are out, close this repository down.

## Depends on

- TimeWarpEngineering/timewarp-nuru#650
- TimeWarpEngineering/timewarp-ramani#058
- TimeWarpEngineering/timewarp-terminal#066

This also waits for releases of Nuru, Ramani and Terminal without the dependency, and for Steven, who has to do or approve the steps on nuget.org and GitHub.

## Checklist

- [ ] Check that no `master` in our organization references the package any more, and that the newest published Nuru, Ramani and Terminal do not depend on it.
- [ ] Say in `readme.md` that the package is retired and why.
- [ ] Close the open tasks 023 and 005 as not needed.
- [ ] Remove the repository from the lists that name our repositories, such as the ones ganda and the website use.
- [ ] Steven: mark the package as deprecated on nuget.org. Do not unlist versions that older packages still need.
- [ ] Steven: archive the repository on GitHub.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Decision on RR-core-03 of the repository review in task 030. Steven agreed on 2026-12-26 to take the suggestions of the reviews. The published 2.1.0 betas contain Debug builds (RR-core-01). They are not repaired, because every user drops the package.
