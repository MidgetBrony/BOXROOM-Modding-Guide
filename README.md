# BOXROOM modder documentation

Community documentation for building BOXROOM mods, using Rusty's public SDKs, and distributing releases through BoxMate. Independently maintained; native game behavior is documented from the source snapshot identified below.

Browse the current guide here or use **Code → Download ZIP** to get the current starter with it. [Tagged downloads](https://github.com/MidgetBrony/BOXROOM-Modding-Guide/releases/latest) are snapshots and may lag the GitHub guide. This repository contains documentation and starter source, not the SDK binaries or exported game assets.

Audience: developers building MelonLoader mods for BOXROOM. The December 2026 workflow review checked the public catalogue, local mod source and the installed Windows Mono game. The SDK references below retain their individually dated baselines.

## Never coded before?

**[Start here: BOXROOM modding from zero](Start-Here/README.md).** Start with File Explorer, build a ready-made mod, change one button, and make it count clicks. Each lesson shows what to click, what you should see, and how to undo it. The full technical references are still here when you need them.

## Read the technical guides

- **New to modding? [Make your first mod](First-Mod.md), then [pick a beginner project](Beginner-Projects.md).**
- [MediaAPI: custom media, libraries, cases and save identity](MediaAPI.md)
- [ModsPanel: settings and gameplay menus](ModsPanel.md)
- [BoxMate: manifests, dependencies, packaging and updates](BoxMate.md)
- [Pick an implementation pattern](Mod-Patterns.md) and [find a real project to learn from](Mod-Examples.md).
- [Reverse-engineer your local BOXROOM install](Reverse-Engineering.md) with ILSpy and a worked wall placement example.
- [Historical native reference: media, placement, saves, interactions and menus](Game-Integration.md)
- **Working with a coding agent?** Copy the optional [AGENTS.md](AGENTS.md) into your own mod repository root.

## Choose the right entry point

| You want to add… | Start with |
| --- | --- |
| A settings page for your mod | `ModsPanelApi.RegisterSection` |
| A picker, remote control or other temporary gameplay UI | `ModsUi.CreateMenu` |
| A new collectible media type with shelf and loose cases | `MediaTypeDefinition` and `MediaApi.Register` |
| A standard media library folder selector | `MediaLibraryFolderOptions` |
| A reader, player or custom inspect action | `OnOpen` or `MediaInspectDefinition` |
| A change to a native interaction | Verify the native method and its callers before adding a narrowly scoped Harmony patch |
| Installable releases, SDK dependencies or a companion tool | [BoxMate manifest and packaging guide](BoxMate.md) |

## Dependencies and development setup

The inspected SDK projects target `netstandard2.1`. Build against the assemblies supplied by the BOXROOM installation you intend to support. The exported Unity project is useful for investigation; the installed managed assemblies are the runtime references.

| Component | Namespace / assembly | Runtime files |
| --- | --- | --- |
| ModsPanel 2.6.2 | `ModsPanel` / `ModsPanel.dll` | `Mods/ModsPanel.dll` |
| BR-MediaAPI 1.0.2 | `BR_MediaAPI` / `BR_MediaAPI.dll` | `Mods/BR_MediaAPI.dll`, `Mods/brmediaapi_assets`, and ModsPanel |
| BOXROOM media interfaces | `SteamShelf.Media` | Reference the game's `Assembly-CSharp.dll` |

Both SDKs support a private `Directory.Build.user.props` file for `GamePath`. Follow the example supplied with each repository. Build the SDKs with deployment disabled:

```powershell
dotnet build -c Release -p:DeployToGame=false
```

For consumer mods, reference the SDK DLLs plus the game, MelonLoader and Unity assemblies your code actually uses. Mark game/runtime references `Private=false` so your build does not package copies of the game's assemblies. The SDK example project is a useful starting reference for the required assembly locations.

Dependency declarations use assembly names. For a mod using both SDKs:

```csharp
[assembly: MelonAdditionalDependencies("BR_MediaAPI", "ModsPanel")]
```

The MediaAPI product name contains a hyphen, but its assembly name contains an underscore. A ModsPanel-only mod can declare just `ModsPanel`.

## Ownership and compatibility

Your mod owns configuration values, content scanning, content formats, playback/readers and any custom artwork. ModsPanel owns UI rendering and menu input handling. MediaAPI owns the shared routing that connects registered media to BOXROOM.

Keep media IDs, item IDs and placeable IDs stable after release. Treat configuration keys as persistent identifiers too. Avoid patching a shared route already handled by an SDK unless you have established that the API cannot provide the required behavior.

## Validate a release

1. Build against the intended BOXROOM and SDK versions.
2. Install the packaged files into a test installation and inspect the MelonLoader log for missing dependencies and patch errors.
3. Exercise settings, keyboard/mouse and controller menus, closing and reopening, and scene transitions.
4. For custom media, test source-box withdrawal, shelves, inspection, loose placement, save/load, search and deletion/refill.
5. Refresh a library while items are placed; confirm that item identity and availability remain consistent.
6. Check the exact release archive contains your runtime files and required assets.

A successful build checks compatibility with referenced types. It does not establish that input, visuals, saves or gameplay work in the running game.

## Evidence and scope

Corrections and first-mod experiences are welcome. See [Contributing](CONTRIBUTING.md) for what to include.

The December workflow check used BOXROOM 1.3.1 (Windows x64 Mono, Unity 6000.3.11f1), MelonLoader 0.7.3 and ILSpy CLI 11.2.0.10050. The unchanged starter built with zero warnings/errors against the installed references using .NET SDK 10.0.400. No game launch or SDK deployment was needed. See the [examples index](Mod-Examples.md) for audit scope.

The original API references remain based on these inspected source revisions:

| Repository | Source version | Commit |
| --- | --- | --- |
| BR-MediaAPI | 1.0.2 | `02ce17f695555ae96d4e56c397b0576bebbb76a4` |
| ModsPanel | 2.6.2 | `1e88ae8a50475cb0e9112c4501ed011f375caaba` |
| BoxMate | 1.4.4 | `737f8464c2a606c7e6ef3f2f77a981e202cbab09` |
| BoxMate-Mods catalogue | Schema 1 | `2ba0186bd2a1db65f3e2e7485a4021f3ff5093c5` |

These are inspected source versions, not a claim about the latest public releases. Code snippets are integration examples checked against the source signatures; they have not been compiled or exercised in-game as part of this documentation pass.

The native source reference uses the supplied replacement export `AssetRipper_export_20260801_141059/ExportedProject/Assets`, with code under `Scripts/Assembly-CSharp`. It is an older snapshot than the SDK source baseline. The game integration page distinguishes native snapshot behavior from SDK behavior. This documentation package does not include exported game implementations or assets.
