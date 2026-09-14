# Project: Random Game Picker

**First version:** press Run project and display one name from the loaded Steam-game library. It chooses a game; it does not launch anything.

Expected result: “Try: [a game from your library]”. An empty library gets a useful message rather than an exception.

## Start here

Use [the starter](../First-Mod.md). Add `using System.Linq;` and `using SteamShelf.Media;`. No MediaAPI dependency is needed for this native Steam-library lookup.

## Make the change

1. Add `private readonly Random picker = new Random();` inside `Core`. Keep one generator rather than creating a new one for every click. If you import `UnityEngine`, use `System.Random` explicitly to avoid its identically named type.
2. Replace `RunProject()` with:

```csharp
private void RunProject()
{
    IMediaLibrary library = MediaLibraryRouter.GetLibrary(eMediaType.SteamGame);
    if (library == null)
    {
        ModsUi.ShowToast("Game library is not ready. Load your room and try again.");
        return;
    }

    IMediaItem[] games = library.GetKnownItems()
        .Where(item => item != null && item.Ref.IsValid())
        .ToArray();
    if (games.Length == 0)
    {
        ModsUi.ShowToast("No games are available yet.");
        return;
    }

    ModsUi.ShowToast("Try: " + games[picker.Next(games.Length)].DisplayName);
}
```

3. Build and press the button several times with a loaded library. A random picker can repeat a result; that is not necessarily a bug.
4. Rename the section and button to explain the feature. Remove the starter message/Save controls if you do not use them.

`GetLibrary` can log an error when the requested library has not registered; this snippet handles its null result. Avoid calling it continuously during startup. Querying only when the button is pressed keeps the first version simple.

## Finished when

- The selected item belongs to the loaded Steam library.
- Empty and not-ready libraries are handled.
- A one-game library always returns that game.
- Repeated clicks do not create extra UI sections or launch a game.

## Optional next steps

Add an avoid-last-pick option, filters, cover art, then a separate explicit Launch button. Do not add launching to the random-choice action without making that behavior clear to players.

## Source trail

`SteamShelf/Media/MediaLibraryRouter.cs`, `IMediaLibrary.cs`, `IMediaItem.cs`, `MediaRef.cs`. See [the native media pipeline](../Game-Integration.md).
