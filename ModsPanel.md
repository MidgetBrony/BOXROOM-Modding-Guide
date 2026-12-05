# ModsPanel

> New to this? Start with the [plain-English version](Start-Here/ModsPanel.md).

ModsPanel provides shared settings and temporary gameplay menus. Namespace and assembly name: `ModsPanel`. This reference covers the inspected 2.6.2 source.

For newer APIs, check the installed assembly and the [ModsPanel releases](https://github.com/MidgetBrony/ModsPanel/releases). For example, [2.7.9](https://github.com/MidgetBrony/ModsPanel/releases/tag/v2.7.9) adds opt-in Enter submission for single-line menu text fields. If you use that feature, set the corresponding minimum dependency and test Enter, button click, Escape, controller focus and return to gameplay.

## Settings versus gameplay menus

Use `ModsPanelApi` for values the player changes in the game's Mods → Mod Settings screen. Use `ModsUi` for contextual interactions such as choosing a room, controlling playback or editing a selected object. Your mod owns the values and persistence; the settings API does not save arbitrary values for you.

## Register a settings section

This method is a complete UI registration example; its value is intentionally held in memory. Call `RegisterSettings` during your mod's initialization and replace the setter with your persistence code for a released mod.

```csharp
using ModsPanel;

public static class ExampleSettings
{
    private static bool enabled = true;

    public static void RegisterSettings()
    {
        ModsPanelApi.RegisterSection("com.yourname.boxroom.example", "Example Mod", 100)
            .Clear()
            .AddToggle("enabled", "Enable feature", () => enabled, value => enabled = value)
            .AddLabel("help", "Controls whether the example feature is active.");
    }
}
```

`RegisterSection(string ownerId, string title, int order = 0)` creates or retrieves a section. A blank owner ID throws. Matching owner IDs are case-sensitive. Re-registering updates title/order and returns the existing section; it does not remove existing controls. Use `Clear()` before rebuilding the complete definition.

Sections sort by ascending order, then title ignoring case. `UnregisterSection(ownerId)` removes your section. Control additions append rows; a repeated control ID does not replace a previous row. Use stable, distinct IDs anyway so ownership and later maintenance remain clear.

## Settings control reference

All methods below return `ModSection` for chaining. Types are C# delegate types.

| Method | Parameters |
| --- | --- |
| `AddFolder` | `string id, string label, Func<string> getValue, Action<string> setValue, Func<string> getStatus = null, Action refresh = null, string browseTitle = null` |
| `AddButton` | `string id, string label, string buttonText, Action pressed` |
| `AddToggle` | `string id, string label, Func<bool> getValue, Action<bool> setValue` |
| `AddText` | `string id, string label, Func<string> getValue, Action<string> setValue, string placeholder = ""` |
| `AddNumber` | `string id, string label, Func<float> getValue, Action<float> setValue, float minimum = float.MinValue, float maximum = float.MaxValue, bool wholeNumbers = false` |
| `AddSlider` | `string id, string label, Func<float> getValue, Action<float> setValue, float minimum, float maximum, bool wholeNumbers = false, string valueFormat = "0.##"` |
| `AddDropdown` | `string id, string label, Func<IReadOnlyList<string>> getOptions, Func<int> getSelectedIndex, Action<int> setSelectedIndex` |
| `AddLabel` | `string id, string text` |
| `AddSpacer` | `string id, float height = 24f` |

Numeric settings use floats even in whole-number mode. Number/slider settings throw when maximum is less than minimum. Dropdown values are option indices; keep indices valid when options change, and map them to stable domain values in your own configuration.

Labels contain fixed text, not a getter. Rebuild the section to change their wording. Folder status has a live getter. Avoid slow scans or network work inside getters because the UI may call them repeatedly. For a media-library folder, prefer MediaAPI's folder integration, which also persists the path and coordinates initial loading.

## Open a gameplay menu

```csharp
using ModsPanel;

public static class ExampleMenu
{
    private static float volume = 0.5f;

    public static void Open()
    {
        ModMenu menu = ModsUi.CreateMenu(
            "com.yourname.boxroom.example.player", "Example Player", "Adjust playback settings.");
        menu.AddSlider("Volume", () => volume, value => volume = value,
                0f, 1f, false, value => value.ToString("0%"))
            .AddButton("Done", () => menu.Close());
        menu.Show();
    }
}
```

Call `Open()` from your gameplay interaction. The example changes an in-memory value; connect the setter to your playback implementation. Buttons do not inherently mean close or accept: explicitly perform those actions in the callback.

## Gameplay control reference

Methods return `ModMenu` unless otherwise stated. Gameplay controls do not take the settings API's separate control ID.

| Method | Parameters |
| --- | --- |
| `Clear` | No arguments; removes items. |
| `AddHeading` / `AddLabel` | `string text` |
| `AddButton` | `string text, Action pressed, string detail = ""` |
| `AddToggle` | `string text, Func<bool> getValue, Action<bool> setValue` |
| `AddSlider` | `string text, Func<float> getValue, Action<float> setValue, float minimum, float maximum, bool wholeNumbers = false, Func<float,string> formatValue = null` |
| `AddDropdown` | `string text, Func<IReadOnlyList<string>> getOptions, Func<int> getSelectedIndex, Action<int> setSelectedIndex` |
| `AddTextInput` | `string label, Func<string> getValue, Action<string> setValue, string placeholder = ""` |
| `AddImage` | `Func<Texture> getTexture, float preferredHeight = 430f` |
| `AddImage` (interactive) | `Func<Texture> getTexture, Action<Vector2> clicked, float preferredHeight = 430f` |
| `AddSpacer` | `float height = 24f` |
| `Show` / `Close` | No arguments; return void. |

Interactive image coordinates are normalized from bottom-left. An image height is clamped to at least 80. Spacer heights are clamped to zero. Unlike settings sliders, gameplay sliders clamp a maximum below the minimum up to the minimum; supply valid ranges instead of depending on this difference.

Settings sliders use a format **string**; gameplay sliders use a formatter **callback**. Settings text entry is `AddText`; gameplay text entry is `AddTextInput`.

## Menu presentation and lifetime

| Property | Behavior |
| --- | --- |
| `OwnerId` | Read-only owner identity. |
| `Title`, `Subtitle` | Mutable displayed text. |
| `Eyebrow` | Defaults to `MOD MENU`. |
| `CloseText` | Defaults to `CLOSE`. |
| `FocusViewer` | Presents the first image prominently with compact actions. |
| `Closed` | `Action` called when the runtime explicitly closes this menu. |
| `IsOpen` | Whether this particular menu is currently open. |

`ModsUi.CreateMenu` creates a new definition each time; it does not retrieve an existing menu by owner ID. Store the definition if you want to reuse it.

Adding controls or calling `Clear()` on an open menu rebuilds it. Changing a title/property alone does not call the rebuild helper: call `Show()` to render those changes. When Next/Previous changes the selected content, update both the content state and the displayed labels/image as needed.

There is one active gameplay menu. Showing another replaces it without invoking the previous definition's `Closed` callback. Close the old menu explicitly first when cleanup must run. `menu.Close()` only closes that menu if it is current; `ModsUi.CloseMenu()` closes whichever menu is current.

Opening from the closed state records cursor lock/visibility, signals native menu cursor state and switches to the UI input map. Closing restores the recorded cursor state and switches to the **Player** input map. It does not restore an arbitrary previous input map. Treat these as gameplay menus and test transitions carefully when opening from another native menu or Photo Mode.

Keep `Closed` suitable for either cancellation or a successful close. If your workflow needs that distinction, maintain an explicit accepted/cancelled flag. Release consumer-owned resources and event subscriptions when the workflow ends.

## Notifications and controller prompts

```csharp
ModsUi.ShowToast("Library refreshed", 4f);
bool anyMenuOpen = ModsUi.IsMenuOpen;
```

`ModsUi.GetControllerGlyph(string controlPath)` returns a controller-family `Sprite` for an Input System gamepad path. The packaged glyph artwork is embedded in ModsPanel. Test keyboard/mouse, controller navigation, text-edit confirmation, dropdowns, sliders and returning control to gameplay.

## Common problems

| Symptom | Likely cause |
| --- | --- |
| Settings rows duplicate | Repeated registration appended controls without `Clear()`. |
| Settings reset at launch | Values were never saved by the consumer mod. |
| A media folder section disappeared | Another registration cleared the section using the same owner ID. |
| Menu cleanup did not run | A different menu replaced the old one without explicit close. |
| Header stays stale | Property changed without re-showing the menu. |
| Slider example fails to compile | Settings format string and gameplay formatter callback were mixed up. |
| Closing from another UI restores the wrong controls | Gameplay menu close returns to the Player input map. |

## Source references

Relative to ModsPanel: `Api/ModsPanelApi.cs`, `Api/ModsUi.cs`, `Runtime/ModMenuRuntime.cs`, `Core.cs` and `ModsPanel.csproj`. See the [source baseline](README.md#evidence-and-scope).
