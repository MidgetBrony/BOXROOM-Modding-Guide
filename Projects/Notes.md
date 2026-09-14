# Project: Personal Room Notes

**First version:** a saved personal note in Mod Settings. The note is global across your saves. Separate notes for each room are a later feature.

Expected result: write “Find a smaller shelf for the records”, save, restart and read the same note.

## Start here

[The starter](../First-Mod.md) already contains almost all of this version. Begin by changing its wording and making persistence understandable. No MediaAPI dependency is needed.

## Make the change

1. Rename the settings section to “Personal Notes” and the field to “My note”. Rename Save text to “Save note”.
2. Give the mod its own assembly identity, owner ID and user-data directory. Keep all namespace/type references consistent.
3. Set the default `Text` to an empty string. Keep file reading guarded by `File.Exists` and its error handler.
4. Use Run project as “Preview note”, or remove that button if the visible field is sufficient.
5. Save only through the explicit Save action. Test that changing the field without saving does not silently promise persistence.
6. Read a note containing punctuation and non-English characters after restarting. The current file-based approach also keeps the data easy to inspect while learning.

`AddText` is a single-line setting, so describe this version as a short note. A scrolling multiline editor is outside the first version's scope.

## Finished when

- A new installation works without an existing note file.
- Saving and restarting preserves the note, including Unicode text.
- An empty note saves successfully.
- A failed file write produces an error message instead of “saved”.
- The mod never edits or replaces BOXROOM's native room-state file.

## Optional gameplay menu

After the settings version works, add a gameplay trigger and open a `ModMenu` with `AddTextInput`, Save and Close buttons. The settings API uses `AddText`; gameplay menus use `AddTextInput`.

Do not open the gameplay menu from inside a native settings menu without handling the input transition: ModsPanel gameplay-menu closure switches to the Player input map. Close native UI and trigger the menu during gameplay, or implement a deliberate restoration path.

## Optional per-save notes

Use `SaveManager.CurrentSlot` as an initial per-save key only after verifying that a slot is loaded. A slot is not a unique ID for a physical room inside the layout, and slot numbers can be reused after deletion. Handle those cases before calling this a permanent room-identity system.

## Source trail

Starter `Core.cs`: `SaveText` and configuration reading. ModsPanel `Api/ModsPanelApi.cs`: `AddText`. [ModsPanel persistence and menu behavior](../ModsPanel.md).
