# Reverse-engineer BOXROOM for a mod

> New to this? Start with the [plain-English version](Start-Here/Reverse-Engineering.md).

This walkthrough uses a local installation you are authorized to inspect. It maps native game behavior so you can write your own MelonLoader plugin. It does not modify game binaries. Keep decompiler output, extracted Unity assets, game DLLs and real player saves outside your repository. Publish your own code, observations and self-made fixtures, not a game dump.

## 1. Identify the exact game build and runtime

In Steam, open BOXROOM's **Manage → Browse local files**. On the Windows Mono build inspected for this guide, the directory contains `BOXROOM.exe` and `BOXROOM_Data/Managed/Assembly-CSharp.dll`. The latter contains most game-specific managed code. The install folder can have a different name from the storefront title. Don't assume a different platform or a future build uses the same backend. If you don't find the managed assembly, identify the runtime and consult [MelonLoader](https://github.com/LavaGang/MelonLoader) before using this walkthrough; the commands below are for Mono.

Read the Unity and loader versions from an existing `MelonLoader/Latest.log`. If the game version says `UNKNOWN`, record the in-game version or Steam build ID separately. Record the installed assembly hash so your findings can be checked after a Steam update. Set a real install path in PowerShell:

```powershell
$game = 'C:\Games\BOXROOM'
$managed = Join-Path $game 'BOXROOM_Data\Managed'
$asm = Join-Path $managed 'Assembly-CSharp.dll'
Get-FileHash -Algorithm SHA256 -LiteralPath $asm
```

Use installed assemblies as compile references, not C# files emitted by a decompiler. A decompiler reconstructs readable source; it doesn't restore the original project or guarantee that its C# represents every instruction faithfully.

## 2. Inspect one path, not the whole game

Open `Assembly-CSharp.dll` in [ILSpy](https://github.com/icsharpcode/ILSpy) and use **Analyze** to inspect callers and references. Load companion assemblies from the same `Managed` directory when needed. Or install `ilspycmd` from the [ILSpy project](https://github.com/icsharpcode/ILSpy/tree/master/ICSharpCode.ILSpyCmd) with its required .NET runtime, and list or print just the types you need:

```powershell
ilspycmd -l c -r $managed $asm |
  Select-String 'SaveManager|RoomDataManager|ObjectPlacer|Menu_CustomGame'
ilspycmd -t SteamShelf.PlayerTools.ObjectPlacer -r $managed $asm
ilspycmd -t SteamShelf.Save.SaveManager -r $managed $asm
```

Start from a reproducible action. Record the entry point, exact declaring type and parameter types, the caller, who actually owns the state, when the relevant Unity objects exist, and what must continue working without your mod. Inspect IL when a branch, closure or async wrapper is unclear. Don't treat decompiled local names or binder-generated names as a stable API.

## 3. Worked example: a wall placement hook

**Question:** The stock preview snaps towards the wall. Where could you add an optional roll without changing the save format?

1. Reproduce it with one stock poster in a disposable room. Compare a hovered wall, free placement and a floor prop. Start at `SteamShelf.PlayerTools.ObjectPlacer.UpdatePlacement`. On the inspected build, this overload takes five Boolean parameters: free placement, rotate left/right, and rotate left/right held. Follow the call to the private wall-alignment helper and check where the preview transform consumes it.
2. Follow the call from `SteamShelf.PlayerTools.FurnitureMoveTool` and distinguish a preview from a saved object moved in place. A preview-only fix is not proof a placed item updates correctly.
3. Inspect `IPlaceable` and the native rotation field in `PlaceableSaveState`. You want the resulting orientation to travel through the ordinary placement/save path, not a new sidecar keyed to a transient Unity instance.
4. If no SDK hook covers it, start with a narrowly scoped [Harmony](https://harmony.pardeike.net/articles/patching.html) observation patch. Log one action under an opt-in diagnostic toggle. Compare stack/call order with your notes. Then modify only the proven branch. For an IL patch, require an unambiguous match and leave native behavior unchanged when it doesn't match.
5. Check preview, placement, Move Tool, non-wall placement, and save/reload on both keyboard and controller where applicable. Document the cases actually tested.

Try the same process with a harmless UI investigation: search for `SteamShelf.UI.Menu_CustomGame` from the add/edit form, then follow its registration path separately from `SteamShelf.SteamGameCache` and from room placement. The title in the UI is not a save key. See [the persistence recipe](Mod-Patterns.md#safely-change-room-or-library-data).

## 4. When you need a prefab

Code answers “which component is required?” Inspect the actual live hierarchy, renderer, material slots, collider and layers to answer “where is it attached?” If you have a local authorized [AssetRipper](https://github.com/AssetRipper/AssetRipper) export, use script GUIDs and referenced asset GUIDs to follow prefab/scene bindings; corroborate what you find against the installed build. A reconstructed export is research material, not a drop-in mod project. For a licensed stock visual you need at runtime, look it up from the player's own game where appropriate rather than repackaging game assets. Clone and change only the pieces you own; do not mutate a shared material or prefab for every player object.

## 5. Verify and leave a trail

- Compile against the same installed files, with deployment disabled. Prefer documented SDK hooks before native patches.
- Make a disposable room and baseline copy. When investigating a save, change one thing in the game, then compare copies of the before/after data. Don't use real player saves as fixtures.
- Test the actual click/input, repeat across a room switch, and test with the mod disabled or with dependencies absent as appropriate. Remove tracing or make it opt-in.
- In bug reports, include the game build, relevant assembly hash, full method signature, expected/observed behavior and a short redacted log. Don't attach private exports.

**Verification for this page:** The Windows paths and type names above were checked against BOXROOM 1.3.1 (MelonLoader 0.7.3), with ILSpy CLI 11.2.0.10050. The historical [game-source reference](Game-Integration.md) is a map of an older export, not a promise that every field or method is still identical.
