# BOXROOM game-source reference

> New to this? Start with the [plain-English version](Start-Here/Game-Integration.md).

This page describes the AssetRipper export identified as `AssetRipper_export_20260801_141059`, inspected on 14 September 2026. Native behavior is specific to this export; confirm signatures against the installed game when building a mod. SDK behavior is identified separately.

For a current installation, start with [Reverse-engineer BOXROOM](Reverse-Engineering.md), then use this snapshot as a map rather than as a signature reference. For example, the early export lists two named native media types; [Boxroom-TV 4](https://github.com/MidgetBrony/Boxroom-TV) extends the later native Video pipeline. Always check your installed enum and router before assigning a type.

All source paths below are relative to `Assets/Scripts/Assembly-CSharp`. Some game classes are in the global namespace: do not infer a `SteamShelf` namespace from their purpose.

## Where to begin

| Area | Source entry point | What it owns |
| --- | --- | --- |
| Media startup | `SteamShelf/Media/MediaBootstrap.cs` | Native library registration and album scan startup. |
| Media lookup | `SteamShelf/Media/MediaLibraryRouter.cs` | Libraries indexed by type and forwarded readiness events. |
| Shelf visuals | `ShelfItemFactory.cs` | Native shelf-item construction. |
| Shelf/container state | `SteamShelf/Placeables/PlaceableMediaContainer.cs` | Slots, reservations, item lookup and container interaction. |
| Catalogue/placeables | `SteamShelf/Placeables/PlaceableManager.cs` | Data loading, ID lookup, instantiation and sprites. |
| Imported furniture | `SteamShelf/Placeables/ModsPlaceableLoader.cs` | Subscribed Workshop model loading. |
| Player interaction | `SteamShelf/PlayerTools/PlayerInteractionTool.cs` | Look targets, held media, pickup and interact dispatch. |
| Custom interactions | `IInteractable.cs` | Primary and alternate interaction callbacks. |
| Room reconstruction | `RoomDataManager.cs` | Room geometry and restoring placed objects. |
| Save coordination | `SteamShelf/Save/SaveManager.cs` | Slots, settings, room state, load and save scheduling. |
| Native menus | `SteamShelf/UI/Menu.cs` | Input receiver lifecycle, selection, cursor and animations. |
| Input | `SteamShelf/Input/InputManager.cs` | Input maps, device changes and receivers. |

## Native media pipeline

The export defines `SteamGame = 0` and `CDAlbum = 1` in `eMediaType.cs`. These are the only named native media values in this snapshot.

`MediaBootstrap.Initialize` creates the Steam and album libraries, registers both with `MediaLibraryRouter`, and configures the album system. Its `Start` awaits the album scan. On destruction it unregisters the two native types and disposes their library instances.

The router indexes `IMediaLibrary` by `HandledType` and forwards `OnItemReady` and `OnLibraryReady`. `UnRegister` disconnects those event handlers. Registering directly over an existing type replaces the dictionary value without first disconnecting the old library; MediaAPI avoids this when attaching its libraries by unregistering first.

`GetLibrary` logs and returns null for an unknown type. In this export, synchronous `GetItemSync` and type-specific `GetKnownMedia` dereference that result without a null check, while `GetItemAsync` returns a completed null result when no library exists. Establish registration before requesting synchronous native lookups.

`ResetAllTrackingStates` explicitly resets Steam and album tracking. It does not enumerate custom libraries. Custom media authors must verify their own room-change and refresh tracking through the SDK lifecycle.

The native `IMediaItem` interface supplies `Ref`, `DisplayName`, load/cover state and mutable spawned/in-hand flags. `IMediaLibrary` matches the contract shown in the [MediaAPI guide](MediaAPI.md#library-contract).

## Why registration alone does not add a media type

`ShelfItemFactory.Create(eMediaType type, Transform parent)` obtains `SteamLibraryConfig` and switches between the Steam and album shelf prefabs. Other values log an unsupported-media error and return null.

MediaAPI patches this factory and container acceptance for registered custom types. It also connects custom placeables and held/inspect behavior. Use the SDK registration rather than just casting a number to `eMediaType` and inserting a library in the router.

## Containers and reservations

`PlaceableMediaContainer` requires a `BoxCollider`. It maintains visual shelf items, resolved item slots and pending `MediaRef` loading slots. `Initialise()` derives capacity from the collider's configured axis and spacing, prepares slots and subscribes to `PlayerInteractionTool.SpawnedMediaDemanded`.

The export uses a base spine width of `0.036f`, plus nonnegative slot spacing. Slot transforms also depend on the container axis and stack rotations; prefab orientation must be checked inside a real container.

The static reservation set exposes `ReserveMedia`, `UnreserveMedia`, `IsMediaReserved` and `HasAnyReservedMedia`. Older `*AppId` helpers translate Steam IDs into media references. Pending reservations prevent unresolved saved content from being treated as freely available. Container destruction clears its pending reservations and removes its demand handler.

Use the existing container operations for pickup/swap rather than editing visual objects alone. Visual state, slot state, tracking flags and save state must describe the same item.

## Placeable data and runtime objects

`PlaceableManager` asynchronously loads native and Workshop placeable data, then appends it to `AllPlaceables`. `PlaceableDataLoaded` is invoked from a `finally` block, so the callback means the loading attempt finished; it does not prove that every asset loaded successfully.

`GetDataByID(string id)` searches that list. `InstantiatePlaceableAsync(PlaceableData data)` and `GetSpriteAsync(data)` choose the native or Workshop loader using `data.IsLoadedFromMod`. An arbitrary custom prefab is not automatically available to either loader just because you construct a `PlaceableData` object.

MediaAPI handles its custom IDs with patches to data resolution and instantiation. It separately registers its source boxes after placeable data loads.

## Native Workshop furniture format

The inspected `ModsPlaceableLoader` queries subscribed Steam Workshop entries tagged `Placeable`, obtains installed folders, and reads `manifest.json`. This is the game's furniture content pipeline; it is separate from MelonLoader DLL loading and from any external mod-manager manifest format.

`SteamShelf/Placeables/ModManifest.cs` contains:

| Field | Type / purpose |
| --- | --- |
| `ID` | String; persistent placeable identity. |
| `DisplayName` | String; display name. |
| `PlacementType` | String parsed as the native `PlacementType` enum. |
| `ToolType` | String parsed as `EToolType`. |
| `ModelPath` | Model path combined with the Workshop item folder. |
| `SpritePath` | Preview image path combined with that folder. |
| `Scale` | Float; defaults to 1, with nonpositive values replaced by 1 when loading. |

The loader imports the model using GLTFast, creates a named root, applies scale, adds `PlacementTag`, creates convex mesh colliders and assigns an Obstacle or Prop layer according to placement type. It also sets up a `PlaceablePainter`. Sprite loading decodes image bytes and constructs a Sprite.

These facts describe the import path. They do not establish a complete authoring/export specification for every supported asset type.

## Saveable object contract

`SteamShelf.Placeables.IPlaceable` defines:

```csharp
PlaceableSaveState SaveState { get; }
void PopulateFromLoad(PlaceableSaveState saveState);
void LinkSaveState(PlaceableSaveState saveState);
void RefreshSaveStateReference(PlaceableSaveState newState);
void OnPlaced();
void OnPickedUp();
void OnDeleted();
```

`PlaceableSaveState` is in `SteamShelf.Save`, not `SteamShelf.Placeables`. Its fields are `ID`, `Position`, `Rotation`, `CustomData` and `PaintMaterialID`. Keep your media-specific serialization inside `CustomData` and retain the surrounding native state.

During reconstruction, `RoomDataManager` resolves each saved ID through `PlaceableManager`, awaits instantiation, and calls `PopulateFromLoad` when the returned root implements `IPlaceable`. Missing data or failed instantiation is logged and skipped. A custom component only on a child will not satisfy that root `TryGetComponent<IPlaceable>` lookup.

`RoomStateSave` contains the room layout, doors, windows, placed objects, player position/rotation and `IsLoadedFromMod`. Avoid rebuilding a room save just to change one custom field; preserve unrelated placement and room structure.

## Save timing and migration points

`SaveManager` holds `RoomState`, `Settings`, `Mods`, `Global`, preview data and the current slot. Slot directories are under `Application.persistentDataPath/Saves/Slot_{slot}`.

`LoadAllData()` calls `Load()` on each registered save file. `LoadRoomFromPath(path)` initializes the room defaults, populates the existing room state from JSON using replacement object handling, and marks it as loaded from a mod.

`SaveAllData()` skips saving when the room is spawning **and** media reservations exist. It gathers per-slot state only for an active slot in the Main scene. Quit handling separately skips saving while room spawning is still underway.

For a necessary custom-ID migration, inspect both ordinary slot loading and imported-room loading, and apply an idempotent transformation before reconstruction. Preserve unknown records and test existing saves. This is an integration recommendation based on the two observed load paths, not a built-in migration API.

## Player interactions

The global `IInteractable` interface defines `OnInteract()` and `OnAlternateInteract()`. `PlayerInteractionTool` dispatches these for its current interactable target subject to its current input/holding/modifier conditions. Pickup and held-media conversion also run through this tool.

The observed look-target code checks `IInteractable` on the hit transform and excludes trigger colliders for that branch. A component on a nearby sibling or only on an unrelated parent may not be found. Follow the collider and transform actually hit when diagnosing a nonresponsive object.

Useful tool state includes `CurrentHeldMediaItem`, `CurrentLookingAtShelfItem` and `LookingAtPlaceableTag`. `SpawnedMediaDemanded` uses a `MediaRef`; the older `SpawnedGameDemanded` uses `SteamGameData`. Prefer the generic route for custom media through the SDK's integration.

When modifying a native interaction, preserve normal behavior except for the specific target and condition your mod handles. Confirm the exact overload and whether the implementation is declared on a base class before patching it.

## Native menu and input lifecycle

`Menu` implements `IInputReceiver`. Its show lifecycle can activate the object, switch input maps, register the receiver, subscribe to device changes, set timescale and an FMOD pause parameter, update the cursor and select a default control.

Its hide lifecycle unregisters input and device-change handlers; post-hide can deactivate the object. Animated show/hide expects configured animation arrays. Constructing a bare GameObject and adding `Menu` does not reproduce an authored native menu.

`InputManager` exposes receiver registration, device-change events, icon lookup and `SwapToInputMap`. The export defines UI, Player and PhotoMode maps. Native menus also emit `Menu.MenuCursorStateChanged`, so changing only Unity cursor visibility is not the full input transition.

Use [ModsPanel](ModsPanel.md) for ordinary mod UI. Its runtime owns the gameplay-menu integration and documents the limits of its input restoration.

## Tracing assets in the export

Start from the behavior's serialized fields, then locate the scene or prefab component using its script GUID from the matching `.cs.meta` file. Follow referenced asset GUIDs through their `.meta` files. Inspect the actual hierarchy, component placement, renderer and collider rather than selecting an asset by a similar filename.

The supplied Assets folder includes Scripts, Scenes, Prefabs, Data, Material, Mesh, Texture2D, Resources and other exported asset categories. Folder names are a discovery aid, not proof that an asset is used in a particular scene. This documentation pass traced code; it did not visually validate scene geometry or rebuild the exported Unity project.

## Compatibility verification

After a game update, compare the native methods your mod patches, the interfaces it implements and the serialized fields it depends on. Rebuild against the new managed assemblies and test room load, source boxes, menu closure and controller interaction. Keep native-source snapshot evidence separate from live validation of a current game build.
