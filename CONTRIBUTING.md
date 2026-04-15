# Contributing to RimAI Core

This repository is buildable, but it is not a clean-slate project. Please contribute with the assumption that some code and documentation are mid-migration from older V4 material to the current V5-oriented structure.

## Before You Change Anything

- Read `README.md`.
- Read `docs/README.md`.
- Read `docs/ARCHITECTURE_V5.md` if your change affects architecture, prompting, orchestration, persistence, or stage flows.
- Check whether the file you are editing lives in active code or archived docs.

## Ground Rules

- Prefer small, reviewable pull requests.
- Do not treat `docs/old/` as the current spec.
- Keep README-style docs factual. Avoid roadmap claims unless they match the code.
- If you change behavior, update the relevant docs in the same PR.
- If you add a new system boundary, document the ownership and allowed dependencies.

## Setup

Prerequisites:

- Visual Studio 2019+ or a compatible `dotnet` SDK environment
- .NET Framework `4.7.2`
- RimWorld `1.6`
- the sibling repository `..\Rimworld_AI_Framework`

Build:

```powershell
dotnet build .\Rimworld_AI_Core.sln -v minimal
```

Notes:

- The project file includes a post-build deployment target.
- Verify the deployment path logic in `RimAI.Core/RimAI.Core.csproj` before building on a new machine.

## Code Expectations

- Follow the existing module boundaries unless your PR is explicitly a refactor.
- Avoid adding new service locator usage through `RimAICoreMod.Container.Resolve(...)` in domain code.
- Prefer `async`/`await` over `.Result`, `.Wait()`, `ContinueWith`, or sync-over-async wrappers.
- Keep RimWorld/Verse access behind the intended world or persistence boundaries.
- Keep file IO behind persistence abstractions where that is already the intended rule.

## Documentation Expectations

- `README.md` explains the repository.
- `docs/ARCHITECTURE_V5.md` explains the target/current architecture.
- `docs/steam/` contains public-facing Steam copy.
- `docs/old/` is archive material and should not be casually updated.

If you are fixing stale docs, prefer removing outdated certainty over inventing a fresh story.

## Pull Requests

A good PR should include:

- a short description of the change
- the reason for the change
- any affected gameplay or UI behavior
- doc updates if behavior or architecture changed
- build/test notes

If you could not run RimWorld validation, say so explicitly.

## Bug Reports

Useful bug reports include:

- exact build or game version
- steps to reproduce
- expected behavior
- actual behavior
- logs, screenshots, or save context when relevant

## Contributors

- [@oidahdsah0](https://github.com/oidahdsah0) - project creator and maintainer
- [@erhan1209](https://github.com/erhan1209) - contributor

## License

By contributing, you agree that your contributions are licensed under the MIT License.
