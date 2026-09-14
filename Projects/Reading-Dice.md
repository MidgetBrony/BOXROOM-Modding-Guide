# Project: Reading Dice

**First version:** pick a registered custom media library, then display a randomly chosen item from it. This consumes a library supplied by another mod. It does not register a new media type.

Expected result: choose a library, press Pick, see an item name. Despite the name, the initial picker can work with any custom media library. It should only claim to choose books after you deliberately restrict it to a verified books registration.

## Start here

Complete [Random Game Picker](Random-Game.md). Install BR-MediaAPI and at least one consumer mod that registers content. Add a `BR_MediaAPI` DLL reference with `Private=false`, declare `MelonAdditionalDependencies("BR_MediaAPI", "ModsPanel")`, and add `using BR_MediaAPI;`.

## Make the change

1. Obtain the current registrations when the player presses a **Refresh libraries** button:

```csharp
MediaTypeDefinition[] choices = MediaApi.RegisteredTypes
    .OrderBy(definition => definition.DisplayName)
    .ToArray();
```

2. Keep that array as a field for both the dropdown's labels and selected-index handler. Do not independently rebuild and sort the options on every callback.
3. Build a settings dropdown from `choices.Select(d => d.DisplayName).ToArray()`. Handle no choices and clamp/reset the selected index when refreshing.
4. On Pick, validate the index, call the chosen definition's `Library.GetKnownItems()`, and apply the null/empty checks from Random Game Picker.
5. Display the selected model's `DisplayName`. Keep the selected `IMediaItem` if you want a later separate Open action.
6. If storing the chosen library between launches, persist its `Key`. Resolve that key again; array indices are not persistent library identities.

No custom registrations means “Install and load a custom-media mod first”, not “your library is empty”. A registered library with no known items needs a different message: “No items found; check that media mod's folder and refresh settings.”

## Finished when

- No custom-media mods produces a useful explanation.
- An empty registered library does not throw.
- A refreshed dropdown still selects the intended library.
- Every pick belongs to that library.
- Picking does not unexpectedly start a reader or player.

## Optional next steps

Add **Open selected item** using `MediaApi.TryOpen(selectedItem)`. Handle false with an explanation; consumer callbacks may also throw and should be logged. Do not promise that every registered library has an open action.

Add a books-only mode by discovering and documenting the supported mod's stable registration key, rather than guessing a numeric ID or checking whether its display name contains “book”.

## Source trail

MediaAPI `MediaApi.cs`: `RegisteredTypes`, `TryGet`, `TryOpen`; `MediaTypeDefinition.cs`: `Key`, `DisplayName`, `Library`. [MediaAPI guide](../MediaAPI.md).
