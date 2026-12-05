# AGENTS.md

> New to this? Start with the [plain-English version](Start-Here/AI-Help.md).

These are repository instructions for AI coding agents. Humans can ignore this file. If you start your own mod from `Starter/`, copy this file to your new repository root if your agent supports it. In a standalone starter checkout, use the linked [public guide](https://github.com/MidgetBrony/BOXROOM-Modding-Guide), since the Markdown guides are not inside the Starter folder.

## Start here

- Read [First-Mod.md](https://github.com/MidgetBrony/BOXROOM-Modding-Guide/blob/main/First-Mod.md) for setup and the actual starter entry point. In this guide repo it is `Starter/FirstMod.csproj`; in a copied project it is `FirstMod.csproj` at the root. Begin with `Core.cs`, the project file, and `Directory.Build.user.props.example`.
- Pick the least invasive supported route: ModsPanel for UI; BR-MediaAPI for a new media type or a visual-only override; LocalWorkshop or native Workshop for content; Harmony only for a behavior the APIs do not cover. In this repo, read [Mod-Patterns.md](Mod-Patterns.md) for examples.
- Inspect the actual installed reference assemblies and exact overload before using a native symbol. The old export is for navigation only. See [Reverse-Engineering.md](Reverse-Engineering.md). If you do not have the game/version, state what you couldn't verify instead of inventing an API or generating substitute DLLs.

## Work safely

- Use private local `GamePath` or `BOXROOM_GAME_PATH`; keep local props, accounts, tokens, real saves, decompiled game code, binaries and extracted assets out of Git. Reference supplied game/SDK DLLs with `Private=false`. Ship only your mod, licensed dependencies/assets and docs.
- Build without automatic deployment, for example `dotnet build Starter/FirstMod.csproj -c Release` from the guide root. In other projects inspect the deployment target first; pass `-p:DeployToGame=false` where that switch is supported. Don't install, restart, migrate live saves, push, or publish without the maintainer's permission.
- Treat mode changes, room switches and exit as lifecycle boundaries. Unbind owned events, release claims/resources, and restore input and visuals. Don't intercept another mod's logging or shared hooks globally. Default to actionable warnings/errors; make routine tracing opt-in.
- Treat media, placeable, setting and room IDs as persistent. Don't reuse IDs or match rows by display name. For migration or deletion: show affected records, back up before writing, preserve unknown data/shared files, test rollback on copies, and never delete the player's source files.
- Exercise the same entry point a player uses. Check install and dependency loading, core behavior, save/reload, room switch, and keyboard/controller as relevant. Read the log after the action. Report build, offline checks, installed status and live checks separately; don't mark one as proof of another.
- Before a BoxMate release, verify ZIP layout, dependency IDs and minimum versions, exact release-asset checksum and rollback. Read [BoxMate.md](https://github.com/MidgetBrony/BOXROOM-Modding-Guide/blob/main/BoxMate.md).
