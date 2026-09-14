# Project: Favourite Games Picker

**First version:** type a Steam game ID, add it to favourites, persist the list, then randomly select one available favourite. The first version can use settings controls and toasts; a cover-art browser is optional.

Expected result: only IDs the player saved are eligible. Missing games are reported, not silently deleted from the saved list.

## Start here

Complete [Random Game Picker](Random-Game.md) first. Reuse its library-ready checks and single random generator. This project adds a small saved list instead of a new media type.

## Data format

Use a mod-owned text file with one game ID per line. Keeping `MediaRef.Id` as a string matches the game's identity model. Do not use display names or list positions as save keys. This simple format intentionally contains only Steam-game IDs; do not mix album/custom references into it without adding a media-type field.

## Make the change

1. Add a `HashSet<string>` of favourite IDs and a string for the ID being entered. Use a separate `favourites.txt` path under your own user-data directory.
2. Add an ID text field, **Add favourite**, **Remove favourite**, **Save favourites** and **Pick favourite** buttons to the settings section.
3. In Add, trim the ID, reject an empty value, and query the loaded Steam library. Only add when the reference resolves. `HashSet.Add` prevents duplicates.
4. For lookup, use this expression after checking that `library` is available:

```csharp
IMediaItem item = library.GetItemSync(
    new MediaRef(eMediaType.SteamGame, enteredId.Trim()));
```

5. In Remove, remove the entered ID even if the game no longer resolves. Players must be able to remove missing favourites.
6. Save with `File.WriteAllLines`; load existing lines on initialization, trimming and skipping blank lines. Use the starter's error-reporting pattern, and save only when the player requests it.
7. In Pick, resolve each saved ID, keep the non-null results and choose from that temporary list. If none are available, explain whether the library is not ready or no saved IDs resolve.
8. Show a count such as “3 available, 1 unavailable”. Preserve unavailable IDs in the file so temporary library issues do not erase preferences.

Variables in the expression above belong to your implementation; this is a guided extension, not a complete replacement `Core.cs`.

## Finished when

- Adding the same ID twice creates only one favourite.
- Restart preserves the saved IDs.
- Selection comes only from currently resolvable favourites.
- An unavailable saved ID remains recorded and can be removed manually.
- Empty lists and failed writes are handled clearly.

## Optional next steps

Replace manual ID entry with a library dropdown, add favourites to a gameplay menu, or add an explicit Launch action. Cache a consistent list for dropdown labels and index handling so an asynchronous refresh does not make an index point at another game.

## Source trail

`SteamShelf/Media/MediaRef.cs`, `IMediaLibrary.cs`; [ModsPanel dropdowns](../ModsPanel.md) and [BoxMate configuration packaging](../BoxMate.md).
