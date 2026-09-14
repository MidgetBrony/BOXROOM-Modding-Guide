# Project: Room Collection Counter

**First version:** count unique loaded media references whose models report `IsSpawned && !IsInHand`. Label it **Loaded placed media**, because this is a model-state count, not a complete physical inventory of every object in the room.

Expected result: “Loaded placed media: 24”. Furniture is not included.

## Start here

Use [the starter](../First-Mod.md). Add `using System.Linq;` and `using SteamShelf.Media;`. Native library access does not require referencing MediaAPI, although installed custom libraries may appear in the router.

## Make the change

1. Replace `RunProject()` with:

```csharp
private void RunProject()
{
    if (!Singleton<RoomDataManager>.HasInstance())
    {
        ModsUi.ShowToast("Load a room first.");
        return;
    }
    RoomDataManager room = Singleton<RoomDataManager>.Instance;
    if (room.Grid == null || room.IsSpawningRoom)
    {
        ModsUi.ShowToast("The room is still loading. Try again shortly.");
        return;
    }

    int count = MediaLibraryRouter.GetKnownMedia()
        .Where(item => item != null && item.Ref.IsValid()
            && item.IsSpawned && !item.IsInHand)
        .Select(item => item.Ref)
        .Distinct()
        .Count();
    ModsUi.ShowToast("Loaded placed media: " + count);
}
```

2. Rename the button “Refresh count”. Test with a small known collection.
3. Place one case on a shelf, refresh, pick it up, refresh, put it down loose, and refresh again.
4. Compare counts before and after save/load. Record any media type whose model flags do not match the expected lifecycle.

This counts identities, not duplicate physical copies. Items that have not resolved into a library model cannot be counted by this method. Source boxes and custom integrations may use spawned flags differently; validate those cases before changing the wording to “all items in this room”.

## Finished when

- Title-screen and room-loading states receive a useful message.
- A controlled shelf/hand/loose-item sequence produces understood results.
- Duplicate references do not inflate the count.
- The UI accurately describes the count's scope.

## Optional next steps

Break the count down by library, display held items separately, or trace native saved containers for an inventory report. Add automatic refresh only after you understand which events cover the state changes you need.

## Source trail

`SteamShelf/Media/IMediaItem.cs`, `MediaLibraryRouter.cs`, `RoomDataManager.cs`; MediaAPI `MediaItemBase.cs` and `SharedMediaCasePrefabs.cs` for custom-case tracking.
