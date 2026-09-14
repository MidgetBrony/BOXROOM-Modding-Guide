# Project: Room Welcome Message

**First version:** display the starter's saved message once after entering the Main game scene and the room finishes spawning. Here “room entry” means a Main-scene visit, not walking through an internal doorway.

Expected result: a brief “Welcome to my collection!” notification after loading. No notification should repeat every frame.

## Start here

Complete [the starter](../First-Mod.md). Keep `Text`, the text setting and `SaveText()` in `Core.cs`. ModsPanel is the only additional SDK needed.

## Make the change

1. Add `using UnityEngine.SceneManagement;` to `Core.cs`.
2. Add a reference to `UnityEngine.SceneManagementModule.dll`, following the project's existing Unity references and retaining `Private=false`.
3. Add the following members inside `Core`, alongside `RunProject()`. This leaves the Run button available as a manual message preview.

```csharp
private bool welcomePending;

public override void OnSceneWasLoaded(int buildIndex, string sceneName)
{
    welcomePending = sceneName == "Main";
}

public override void OnUpdate()
{
    if (!welcomePending || SceneManager.GetActiveScene().name != "Main") return;
    if (!Singleton<RoomDataManager>.HasInstance()) return;
    RoomDataManager room = Singleton<RoomDataManager>.Instance;
    if (room.Grid == null || room.IsSpawningRoom) return;

    welcomePending = false;
    if (!string.IsNullOrWhiteSpace(Text)) ModsUi.ShowToast(Text);
}
```

This is a recipe snippet, not a verified universal room-loaded event. `RoomDataManager.Start()` initializes the grid and starts reconstruction in the inspected export. Waiting for the grid and spawning flag avoids treating the MelonLoader scene callback as proof that reconstruction has completed.

4. Build, install and load a saved room. Save a different greeting and retry.
5. Leave and re-enter Main. If your game changes saves without reloading Main, this first version does not greet again; add a separate save-transition detector only after tracing that path.

## Finished when

- Exactly one message appears per Main-scene visit after reconstruction.
- The title scene produces no automatic greeting.
- An empty message suppresses the greeting.
- Saved text persists after restart, and ordinary room interaction still works.

## Optional next steps

Add an enabled toggle, a different message per save slot, or a real internal-room entry detector. A physical-room detector needs the player's position and the game's room-grid mapping; do not reuse the scene callback for that claim.

## Source trail

`RoomDataManager.cs`: `Start`, `Grid`, `IsSpawningRoom`. ModsPanel `Api/ModsUi.cs`: `ShowToast`. See [game saves and reconstruction](../Game-Integration.md).
