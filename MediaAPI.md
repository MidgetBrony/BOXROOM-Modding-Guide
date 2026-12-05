# BR-MediaAPI

> New to this? Start with the [plain-English version](Start-Here/MediaAPI.md).

BR-MediaAPI connects a mod-owned media library to BOXROOM's shelf, hand, inspection, placement and source-box systems. Namespace: `BR_MediaAPI`. Reference: `BR_MediaAPI.dll`.

## New type or just a different model?

Use a new `MediaTypeDefinition` for a separate library and persistent media identity. For existing items, BR-MediaAPI 1.1.x provides `MediaApi.RegisterVisualOverride` with a `MediaVisualOverrideDefinition`: a stable key, optional priority, `Matches`, and a `CreateVisual` factory. The context distinguishes `Shelf`, `Loose`, `Held`, and `Inspect`, and gives the native target and anchor bounds. Unregister by your key when unloading. Verify the actual version you depend on and test all four contexts, leaving the native presentation alone where you do not match. See [the 1.1.25 definition](https://github.com/MidgetBrony/BR-MediaAPI/blob/v1.1.25/MediaVisualOverrideDefinition.cs). The rest of this reference retains the original SDK baseline unless otherwise noted.

## Registration and identity

Register a complete definition once from `OnInitializeMelon`. Configure shared case prefabs before registration. Registration is not idempotent: calling it again with the same numeric ID, key or placeable ID throws.

| Field | Contract |
| --- | --- |
| `Id` | New media IDs must be at least `1000`. Pick a unique ID and publish it with your mod. |
| `Key` | Required unique nonblank key; duplicate comparison is case-insensitive. |
| `DisplayName` | Required nonblank player-facing name. |
| `Library` | Required `IMediaLibrary`; `HandledType` must equal `(eMediaType)Id`. |
| `ModelType` | Required type implementing `IMediaItem`. |
| `ShelfFactory` | Required when `AllowOnShelves` is true, which is the default. |
| `PlaceableId` | Stable identifier for a loose case; duplicates are compared case-sensitively. |

`AllowLegacyId` bypasses the minimum-ID check. It exists for compatibility with historical content and should remain false for new mods. An ID being accepted does not mean it has been reserved globally. The SDK's DVD sample uses `1100`; do not copy that value into a new published mod without resolving collisions.

`MediaRef` is the pair of media type and item ID. Use persistent item IDs from your content metadata. Array positions, display names and newly generated IDs on each scan are unsuitable save identities.

## Standard case registration

The following is a registration fragment. Supply your own `ExampleItem`, `ExampleLibrary`, `ExamplePlayer` and chosen permanent ID.

```csharp
using BR_MediaAPI;
using SteamShelf.Media;

var definition = new MediaTypeDefinition
{
    Id = YourPermanentMediaId,
    Key = "com.yourname.boxroom.yourmedia",
    DisplayName = "Your Media",
    ModelType = typeof(ExampleItem),
    Library = ExampleLibrary.Instance,
    OnOpen = item => ExamplePlayer.Open((ExampleItem)item)
};

definition.LibraryFolder = new MediaLibraryFolderOptions
{
    DefaultPath = ExampleLibrary.DefaultPath,
    Reload = ExampleLibrary.Instance.Reload,
    GetStatus = () => $"{ExampleLibrary.Instance.GetKnownItems().Count} items found"
};

SharedMediaCasePrefabs.Configure(definition);
MediaApi.Register(definition);
```

`Configure` loads the shared bundle and assigns shelf, loose, held and placeable-data factories. It preserves an existing nonblank `PlaceableId`; otherwise it generates `BR_MediaAPI_Case_{Id}`. It overwrites the factories it configures, so apply intentional factory overrides afterward and before registration. Missing bundle loading causes `Configure` to throw.

The shared bundle is `brmediaapi_assets` in the Mods directory. It supplies `MediaBoxShelf`, `MediaBox` and `BookBox` prefab contexts. Consumers do not need to depend on the optional Books mod.

## Item model

`MediaItemBase` implements the common model properties:

```csharp
public sealed class ExampleItem : MediaItemBase
{
    public ExampleItem(eMediaType type, string id, string title, byte[] cover)
        : base(type, id)
    {
        Title = title;
        CoverArtBytes = cover;
    }

    public string Title { get; }
    public override string DisplayName => Title;
}
```

| Member | Meaning |
| --- | --- |
| `Type`, `Id`, `Ref` | Immutable model identity; `Ref` is constructed from type and ID. |
| `DisplayName` | Abstract name supplied by the consumer. |
| `CoverArtBytes` | Image bytes; derived classes can set them. |
| `CoverArtLoaded` | True when cover bytes are non-null and nonempty; does not validate image decoding. |
| `IsFullyLoaded` | Defaults to true; protected setter. |
| `IsSpawned`, `IsInHand` | Mutable placement/interaction state used by the integration. |

Keep one authoritative model per item where practical. A refresh that replaces every model with a fresh object can discard its placement flags; handle that explicitly in a production library.

## Library contract

The SDK's DVD sample implements this shape of `SteamShelf.Media.IMediaLibrary`:

```csharp
eMediaType HandledType { get; }
event Action<IMediaItem> OnItemReady;
event Action<IReadOnlyList<IMediaItem>> OnLibraryReady;
IReadOnlyList<IMediaItem> GetKnownItems();
IMediaItem GetItemSync(MediaRef mediaRef);
Task<IMediaItem> GetItemAsync(MediaRef mediaRef);
```

Resolve only references for your handled type. Return the corresponding known model, or null for an unknown reference. The sample implements asynchronous lookup using `Task.FromResult(GetItemSync(mediaRef))`; use genuine asynchronous loading only when your content requires it.

Publish `OnItemReady` when an individual item becomes available and `OnLibraryReady` when the library snapshot is ready. The sample scanner does this after individual folder loads and at the end of its scan. Handle unreadable or malformed entries individually so one bad file does not prevent the rest of the library from loading.

The SDK registers your library with `MediaLibraryRouter` after `MediaBootstrap.Initialize`. Its automatic initial reload is hooked separately after `SteamLibrarySystem.Configure`. Late registration also attaches and reloads when the corresponding stages have already completed. Registration does not automatically scan a library that has no `LibraryFolder` reload configuration.

## Folder settings

`MediaLibraryFolderOptions` creates the standard ModsPanel folder controls. `Reload` is mandatory when this object is supplied.

| Property | Default / use |
| --- | --- |
| `DefaultPath` | Fallback before the player saves a folder. |
| `SettingId` | Defaults to `BRMediaAPI.LibraryFolder.{Key}`. Keep stable. |
| `Label`, `BrowseTitle`, `PanelTitle`, `EmptyStatus` | Derived from the display name when blank. |
| `PanelOrder` | `120`. |
| `Reload` | Called for automatic initial loading, folder changes and Refresh. |
| `LoadOnMediaBootstrap` | `true`; controls automatic loading at the SDK's configured bootstrap stage. |
| `GetStatus` | Optional live status callback. |
| `ShowOpenFolderButton` | `true`. |

Read the selected path using `MediaApi.GetLibraryFolder(type)` or `MediaApi.GetLibraryFolder(key)`. Unknown registrations return an empty string. Without a `SaveManager` instance, the registered default path is returned. Folder changes persist through BOXROOM's settings and call `Reload`.

The generated settings section uses the media definition's `Key` as its owner ID. Do not clear that section from unrelated settings registration; use another owner ID for a separate section.

## Source boxes

`CreateUnplacedMediaBox` defaults to true. The SDK creates a catalogue source box for available unplaced items and manages its shared integration.

| Property | Default |
| --- | --- |
| `UnplacedMediaBoxId` | `BR_MediaAPI_UnplacedBox_{Id}` |
| `UnplacedMediaBoxName` | `{DisplayName} Box` |
| `UnplacedMediaBoxDescription` | A description derived from the display name. |

Use BOXROOM's Secondary action while looking at a custom source box to open its search integration. Registration, source-box filling, reservations and search belong to the SDK. Your library must provide consistent models and identities. Verify restored, in-hand and placed items do not reappear as spare copies, and that deletion makes an item available again.

## Custom physical prefabs

For custom geometry, supply `ShelfFactory` when shelf support is enabled. `PrefabShelfFactory.Create` is the SDK helper for prefab-backed shelf items; custom implementations may return their own `IShelfItem`.

Loose placement requires all of the following:

- Nonblank `PlaceableId`.
- `PlaceableDataFactory` returning `PlaceableData`.
- `LoosePrefabFactory` returning a `GameObject`.
- `HeldPrefabFactory` returning a dedicated held/display `GameObject`.

Supplying only part of the placeable group fails validation. The held factory is additionally required when the full group is supplied. The loose object implements `ICustomMediaProp`, which extends the native `IPlaceable` interface:

```csharp
IMediaItem MediaItem { get; }
void ApplyMedia(IMediaItem item);
```

Implement the inherited `IPlaceable` contract against your referenced game assembly. The SDK's `GenericMediaCaseProp` is a concrete reference for load, save-state linking, placement, pickup and deletion. It serializes `MediaType` and `MediaId` into `PlaceableSaveState.CustomData`, reserves restored identities until their models resolve, and updates `IsSpawned`/`IsInHand` as state changes.

Author separate shelf, loose and held prefab transforms. Each context has different parenting and presentation requirements. Return a fresh instance for each runtime visual; sharing one live object between contexts gives ownership and transform problems.

## Inspection and opening

`OnOpen` receives the model. `MediaApi.TryOpen(item)` returns false for null, unregistered items or items without an applicable action. A generic inspector primary action takes precedence over `OnOpen` when it handles the request; callback exceptions are not turned into a false result.

`MediaInspectDefinition` provides:

| Property | Use |
| --- | --- |
| `PrefabFactory` | Optional `Func<IMediaItem, GameObject>`; falls back to the held visual. |
| `PrimaryActionLabel` | Defaults to `Open`. |
| `OnPrimaryAction` | `Action<MediaInspectContext>` for the inspect action. |
| `OnEnter`, `OnUpdate`, `OnExit` | Inspect lifecycle callbacks. |

The context exposes `Inspector`, `Item`, `Visual`, `Holder` and `Camera` (`Camera.main`). `ReplaceVisual(replacement)` changes the displayed object while retaining the inspect session.

```csharp
definition.Inspect = new MediaInspectDefinition
{
    PrimaryActionLabel = "Read",
    OnPrimaryAction = context => Reader.Open((ExampleItem)context.Item)
};
```

`Reader` is consumer-provided. For visual-only customization, `MediaVisualDefinition.OnHeld` and `.OnInspect` receive a `MediaVisualContext` containing `Item` and `Visual`. `UseGenericInteractionLifecycle` defaults to true; disable it only when your mod supplies the replacement lifecycle itself.

## Lookup surface

| Member | Result |
| --- | --- |
| `RegisteredTypes` | Snapshot collection of registered definitions. |
| `Registered` | Public event fired after registration integration steps. |
| `TryGet(eMediaType, out definition)` | Lookup by numeric type. |
| `TryGet(string, out definition)` | Lookup by key. |
| `TryGetByPlaceableId(string, out definition)` | Lookup by loose-placeable ID. |
| `TryOpen(IMediaItem)` | Attempt the configured open action. |
| `GetLibraryFolder(eMediaType/string)` | Read configured folder. |

There is no public unregister or public availability-notification method in this inspected version. `MediaAvailabilityChanged` and `NotifyMediaAvailabilityChanged` are internal SDK members, not consumer API.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| Registration throws | Required fields, matching library type, duplicate identities, missing factories or bundle. |
| Library remains empty | Reload configuration, configured path, scan errors and library events. |
| Case cannot restore | Stable IDs, library lookup, saved custom data and placeable factories. |
| Case faces the wrong direction | The prefab for the actual shelf/held/loose context. |
| Deleting an item does not refill its source box | Item flags and the SDK deletion path; ensure custom lifecycle code has not bypassed it. |
| Same item appears twice after refresh/load | Model replacement, reservations and restored spawned state. |

## Source references

Relative to BR-MediaAPI: `MediaApi.cs`, `MediaTypeDefinition.cs`, `MediaItemBase.cs`, `ICustomMediaProp.cs`, `MediaLibraryFolderOptions.cs`, `SharedMediaCasePrefabs.cs`, `MediaInspectDefinition.cs`, `MediaVisualDefinition.cs`, `Core.cs`, and `Examples/BR-DVDSample/DvdSampleMod.cs`. See the [source baseline](README.md#evidence-and-scope).
