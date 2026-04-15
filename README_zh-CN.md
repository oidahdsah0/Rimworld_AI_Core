# RimAI Core

[English](README.md) | [简体中文](README_zh-CN.md)

RimAI Core 是建立在 `RimAI.Framework` 之上的 RimWorld 模组仓库，主要包含游戏内内容、聊天 UI、编排、提示词组装、持久化、服务器逻辑与工具执行。

当前仓库状态比较混合：

- 实际代码已经偏向 V5 结构。
- 一部分顶层文档仍然在描述 V4，只能作为历史参考。
- `docs/old/` 是归档目录，不是当前事实来源。

如果你想快速理解当前仓库，请先看 `docs/README.md`、`docs/ARCHITECTURE_V5.md`，再进入 `RimAI.Core/Source` 阅读代码。

## 仓库内容

- `RimAI.Core/`：实际的 RimWorld 模组工程、资源、XML Def、语言文件与源码
- `RimAI.Core.Contracts/`：当前主要用于配置相关类型的轻量 Contracts 程序集
- `docs/`：架构文档、Steam 文案、调试遗留资料与旧版本计划文档

## 当前功能范围

- 通过 `RimAI.Framework` 接入 LLM
- Chat UI 与 Server Chat UI
- Chat、Stage、Persona、Server 的提示词组装
- 工具注册与工具执行器
- 持久化、历史/摘要、人格、Stage 系统
- 建筑、研究、Thought、语言本地化等 RimWorld 内容

## 依赖

- RimWorld `1.6`
- Harmony
- [`RimAI.Framework`](https://github.com/oidahdsah0/Rim_AI_Framework)
- .NET Framework `4.7.2`

## 构建

在仓库根目录执行：

```powershell
dotnet build .\Rimworld_AI_Core.sln -v minimal
```

说明：

- 默认假设同级目录存在 `..\Rimworld_AI_Framework`
- 项目包含 post-build 部署逻辑，会在能解析到 RimWorld 路径时自动复制到 Mod 目录
- 如果你只是阅读或改代码，建议先查看 `.csproj` 中的部署逻辑，再决定是否直接构建

## 推荐阅读顺序

1. `docs/README.md`
2. `docs/ARCHITECTURE_V5.md`
3. `RimAI.Core/Source/Boot`
4. `RimAI.Core/Source/Modules`
5. `RimAI.Core/Source/UI`

## 文档约定

- `README.md` 只描述当前仓库真实状态
- `docs/ARCHITECTURE_V5.md` 是详细的现行架构文档
- `docs/old/` 仅作归档
- Steam 文案位于 `docs/steam/`

## 贡献

具体流程见 `CONTRIBUTING.md`。

## 许可证

MIT，见 [LICENSE](LICENSE)。
