# RimAI Core

[English](README.md) | [简体中文](README_zh-CN.md)

RimAI Core is the gameplay-facing RimWorld mod built on top of `RimAI.Framework`. It contains the in-game content, UI, orchestration, prompt composition, persistence, server logic, and tool execution used by the mod.

This repository is currently in a mixed state:

- The active implementation is V5-oriented.
- Some top-level docs still describe V4 and are kept only for historical context.
- `docs/old/` is archive material, not the current source of truth.

If you are trying to understand the current codebase, start with `docs/README.md` and `docs/ARCHITECTURE_V5.md`, then read the code under `RimAI.Core/Source`.

## What Is In This Repo

- `RimAI.Core/`: the actual RimWorld mod project, assets, XML defs, localization, and source code.
- `RimAI.Core.Contracts/`: the small contracts assembly currently used for configuration-facing types.
- `docs/`: architecture notes, Steam copy, debug leftovers, and archived plans from earlier iterations.

## Current Feature Areas

- LLM gateway integration through `RimAI.Framework`
- Chat UI and server chat UI
- prompt composition for chat, stage, persona, and server flows
- tool registry plus tool executors
- persistence, recap/history, persona, and stage systems
- RimWorld gameplay content such as buildings, research, thoughts, and localization

## Dependencies

- RimWorld `1.6`
- Harmony
- [`RimAI.Framework`](https://github.com/oidahdsah0/Rim_AI_Framework)
- .NET Framework `4.7.2`

## Build

From the repository root:

```powershell
dotnet build .\Rimworld_AI_Core.sln -v minimal
```

Notes:

- The solution expects the sibling repository `..\Rimworld_AI_Framework` to exist.
- The project has a post-build deploy step that copies output into a RimWorld mod folder when it can resolve one.
- If you are only reviewing or editing code, read the `.csproj` post-build logic before assuming the output path is safe for your machine.

## Repo Reading Order

1. `docs/README.md`
2. `docs/ARCHITECTURE_V5.md`
3. `RimAI.Core/Source/Boot`
4. `RimAI.Core/Source/Modules`
5. `RimAI.Core/Source/UI`

## Documentation Policy

- `README.md` should describe the repository as it exists today.
- `docs/ARCHITECTURE_V5.md` is the detailed living architecture document.
- `docs/old/` is archive only.
- Steam descriptions live under `docs/steam/`.

## Contributing

See `CONTRIBUTING.md` for practical contribution and review guidance.

## License

MIT. See [LICENSE](LICENSE).
