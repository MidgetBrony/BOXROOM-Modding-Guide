# BOXROOM mod examples by task

> New to this? Start with the [plain-English version](Start-Here/Mod-Examples.md).

This source index covers the 29 entries in the [BoxMate catalogue](https://github.com/MidgetBrony/BoxMate-Mods/blob/1b8b469f71b81552614561ba38ff5cd7d34710a2/manifest.json) reviewed for this guide, plus shared infrastructure. File names are navigation hints, not stable API. These were source reviews, not fresh playtests of each project. Repository licensing, dependencies and experimental status vary; check each project's README and manifest before reusing code.

## Media, presentation and playback

| Project | Start reading | Pattern |
| --- | --- | --- |
| [BR-BookSystem](https://github.com/MidgetBrony/BR-BookSystem) | `Core.cs`, `BookCatalogueBox.cs` | A new collectible type with its own library, physical books and reader. |
| [BR-Libretro](https://github.com/MidgetBrony/BR-Libretro) | `src/CoreMap.cs`, `src/CorePresentationMap.cs` | Core and format selection is separate from a ROM's identity and case. |
| [Boxroom-TV](https://github.com/MidgetBrony/Boxroom-TV) | `BoxroomTvApi.cs`, `TV/NativeVideoPlaybackBridge.cs` | Extend native Video instead of replacing its save identity; arbitrate display claims. |
| [Boxroom-MusicEX](https://github.com/MidgetBrony/Boxroom-MusicEX) | `AlbumMetadataEnhancer.cs`, `NativeMusicSettings.cs` | Extend native album discovery, metadata and artwork without replacing the library. |
| [Boxroom-RadioStreams](https://github.com/MidgetBrony/Boxroom-RadioStreams) | `RadioPatch.cs`, `StationStore.cs`, `StreamPlayer.cs` | Separate interaction, station data, and playback ownership. |
| [Boxroom-VRScreen](https://github.com/MidgetBrony/Boxroom-VRScreen) | `NativeWindowCapture.cs`, `Protocol.cs` | Isolate OS-specific native capture and test the runtime/platform matrix. |
| [BR-SteamPress](https://github.com/MidgetBrony/BR-SteamPress) | `IssuePublisher.cs`, `MagazineCoverRenderer.cs` | Generate a dated physical publication and stage output before replacing it. |

## Furniture, artwork and catalogues

| Project | Start reading | Pattern |
| --- | --- | --- |
| [Boxroom-LocalWorkshop](https://github.com/MidgetBrony/Boxroom-LocalWorkshop) | `Core.cs`, `LocalWorkshopApi.cs` | Load local placeables and register a catalogue provider. |
| [Boxroom-AchievementPlaques](https://github.com/MidgetBrony/Boxroom-AchievementPlaques) | `Core.cs`, `PlaqueMenus.cs` | Add wall placeables with an in-game settings/creation path. |
| [Boxroom-Cats](https://github.com/MidgetBrony/Boxroom-Cats) | `Core.cs`, `DecorativeCatAnimation.cs` | Separate decorative animation/audio from catalogue registration. |
| [Boxroom-SoundSquare](https://github.com/MidgetBrony/Boxroom-SoundSquare) | `Core.cs`, `SoundSquare.cs` | Add a configurable local sound region and own its lifetime. |
| [Boxroom-WallCalendar](https://github.com/MidgetBrony/Boxroom-WallCalendar) | `Core.cs`, `CalendarFeeds.cs` | Register a wall object and keep network data optional. |
| [Boxroom-Rainbow-Paint-Bucket](https://github.com/MidgetBrony/Boxroom-Rainbow-Paint-Bucket) | `Core.cs` | Extend the normal material-paint flow; persist favorites separately. |
| [Skateboard-Art](https://github.com/MidgetBrony/Skateboard-Art) | `Core.cs` | Hand off to the native image picker, then preserve per-object artwork and crop. |
| [Boxroom-Platform-Icons](https://github.com/MidgetBrony/Boxroom-Platform-Icons) | `ModMain.cs`, `PlatformIcons.cs` | Extend the manual icon picker without replacing automatic/native icons. |

## Room, cache and interaction

| Project | Start reading | Pattern |
| --- | --- | --- |
| [BoxroomMultiRoom](https://github.com/MidgetBrony/BoxroomMultiRoom) | `DoorRuntime.cs`, `DoorLinkManager.cs` | Resolve door links separately from slot selection and scene travel. |
| [Boxroom-Room-Size](https://github.com/MidgetBrony/Boxroom-Room-Size) | `RoomCreation.cs`, `PlotCapacity.cs` | Validate room dimensions at creation before allocating the plot. |
| [Boxroom-QuickFill](https://github.com/MidgetBrony/Boxroom-QuickFill) | `Core.cs` | Use actual container/media state, not just visual occupancy. |
| [Boxroom-Smart-Loader](https://github.com/MidgetBrony/Boxroom-Smart-Loader) | `Core.cs` | Coordinate readiness and room load without equating scan completion with success. |
| [SteamGridBox](https://github.com/MidgetBrony/SteamGridBox) | `SteamGridBoxMod.cs`, `SharedArtworkPicker.cs` | Preview art and require confirmation before replacing the cover. |
| [Boxroom-ItchStand](https://github.com/MidgetBrony/Boxroom-ItchStand) | `ItchLibrary.cs`, `ItchCustomGamePatches.cs` | Check provider identity before reusing a native custom-game ID. |
| [Delisted-Savior](https://github.com/MidgetBrony/Delisted-Savior) | `Core.cs` | Validate a temporary metadata file and keep the last good cache on failure. |
| [BR-FamilyOwned](https://github.com/MidgetBrony/BR-FamilyOwned) | `Core.cs` | Keep launcher compatibility separate from catalog import and presentation. |

## Companion tools (not MelonLoader plugins)

| Project | Start reading | Pattern |
| --- | --- | --- |
| [BR-QImport](https://github.com/MidgetBrony/BR-QImport) | `Fetcher.cs`, `SteamMeta.cs` | Build a native Steam cache from library metadata. |
| [BR-GOGImport](https://github.com/MidgetBrony/BR-GOGImport) | `GogClient.cs`, `Program.cs` | Keep import identity and launcher integration separate. |
| [BR-EpicImport](https://github.com/MidgetBrony/BR-EpicImport) | `EpicClient.cs`, `Program.cs` | Separate a storefront adapter from the cache-writing workflow. |
| [Boxroom-Studio](https://github.com/MidgetBrony/Boxroom-Studio) | `CacheRespitory.cs`, `GameEditor.axaml.cs` | Edit native cache entries in a standalone desktop tool. |
| [Standee-Studio](https://github.com/MidgetBrony/Standee-Studio) | `GlbWriter.cs` | Generate a self-contained GLB for the content pipeline. |
| [Material-Maker](https://github.com/MidgetBrony/Material-Maker) | `MaterialGenerator.cs` | Generate and preview material maps outside the game. |

## Shared infrastructure, prototypes and retired paths

- [ModsPanel](https://github.com/MidgetBrony/ModsPanel) (`Api/`, `Runtime/`): shared UI controls, settings, input ownership and menu cleanup.
- [BR-MediaAPI](https://github.com/MidgetBrony/BR-MediaAPI) (`MediaApi.cs`, `MediaTypeDefinition.cs`, `MediaVisualOverrideDefinition.cs`): shared identity, library routing and physical media.
- [BoxMate](https://github.com/MidgetBrony/BoxMate) (`Models/ManifestModels.cs`, `Services/InstallationService.cs`): discovery, dependency and install behavior. It runs outside the game.
- Local prototypes informed the [worked patterns](Mod-Patterns.md), including wall rotation, paper surfaces, passive room previews, explicit save cleanup, dev-only diagnostics and scene-bound network/audio integrations. They are not public dependencies or download recommendations.
- The same catalogue lists historical Boxroom Plus and Plus Posters as deprecated. Start with current native custom-game/poster behavior, not their historical patches.
