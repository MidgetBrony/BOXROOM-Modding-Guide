# Project: Inspect Object Details

**First version:** while looking at an object in ordinary gameplay, press a development hotkey and display that placeable's name and ID. The information is useful when investigating another mod.

Expected result: “Small Shelf — native-or-custom-id”. Looking at empty space should produce a short “No placeable selected” message.

## Start here

Use [the starter](../First-Mod.md). This is intermediate because the look target belongs to the active player interaction tool and menu input matters. Add references to `Unity.InputSystem.dll` and `UnityEngine.SceneManagementModule.dll`, using the game's managed directory and `Private=false`.

Add these imports:

```csharp
using SteamShelf.PlayerTools;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
```

## Make the change

1. Keep the settings section as a place to explain the hotkey. Do not use its Run button to inspect the current world target: opening settings can change or invalidate the gameplay target.
2. Add this helper inside `Core`:

```csharp
private void ShowLookedAtDetails()
{
    if (!Singleton<PlayerToolController>.HasInstance()) return;
    var controller = Singleton<PlayerToolController>.Instance;
    if (!controller.TryGetCurrentToolAsType<PlayerInteractionTool>(out var tool)) return;
    var tag = tool.LookingAtPlaceableTag;
    var data = tag != null ? tag.PlaceableData : null;
    ModsUi.ShowToast(data == null
        ? "No placeable selected."
        : data.DisplayName + " — " + data.ID);
}
```

3. Add this development trigger inside `Core`:

```csharp
public override void OnUpdate()
{
    if (SceneManager.GetActiveScene().name != "Main") return;
    if (ModsUi.IsMenuOpen || Cursor.lockState != CursorLockMode.Locked) return;
    if (Keyboard.current?.f8Key.wasPressedThisFrame == true)
        ShowLookedAtDetails();
}
```

4. Test F8 while looking at ordinary furniture, a loose prop and empty space. If another mod already uses F8, change the key.
5. For a release, replace the prototype's cursor heuristic with an input guard based on the actual active native UI/gameplay state. A locked cursor alone is not proof that no native controller menu is open. Add a configurable binding and a controller-accessible trigger if you promise controller support.

Shelf media visuals are not guaranteed to have the same placeable target as loose objects. For that optional mode inspect `CurrentLookingAtShelfItem` and its media model separately; do not assume every hit is a `PlacementTag`.

## Finished when

- The displayed ID comes from the actual looked-at tag's `PlaceableData`.
- Empty space produces a useful result with no exception.
- Building/placement tools do not accidentally inspect stale targets.
- The final input guard prevents activation while typing or navigating native menus.
- No object, material or save data is modified.

## Optional next steps

Add an explicit Copy ID button, a separate shelf-media view, or a menu showing component names. Keep scene paths and debug output out of ordinary player UI unless the player deliberately opens the developer view.

## Source trail

`SteamShelf/PlayerTools/PlayerToolController.cs`: `TryGetCurrentToolAsType`; `PlayerInteractionTool.cs`: `LookingAtPlaceableTag`; `SteamShelf/Placeables/PlacementTag.cs`: `PlaceableData`. [Native input and interaction reference](../Game-Integration.md).
