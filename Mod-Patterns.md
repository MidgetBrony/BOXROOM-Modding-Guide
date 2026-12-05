# Build a BOXROOM mod: patterns from real projects

> New to this? Start with the [plain-English version](Start-Here/Mod-Patterns.md).

Use [First Mod](First-Mod.md) for the build setup, then choose the smallest path that owns the behavior you need. [Mod Examples](Mod-Examples.md) lists projects by job; the links point to source, not interchangeable dependencies.

| Goal | Start with | Avoid |
| --- | --- | --- |
| Settings or a temporary picker | [ModsPanel](ModsPanel.md); let it own focus, controls and close behavior | A separate overlay or hard-coded keys when native controls work |
| Add a genuinely new kind of collectible | [MediaAPI](MediaAPI.md); mod-owned library, stable identity, optional presentation | Stuffing new media into the Steam custom-game cache |
| Change how an existing game looks | MediaAPI visual override; keep native media identity | Renumbering, reimporting or changing the launch route |
| Add furniture, props, paints or catalogue entries | Native Workshop for authored assets; LocalWorkshop for local content or its catalogue integration | Shipping stock assets or treating a BoxMate manifest as a furniture manifest |
| Change a native action | [Trace the installed build](Reverse-Engineering.md), then patch the narrowest proven seam | Patching by a similar method name or replacing the whole lifecycle |
| Manage the library from outside the game | Companion tool with backup/write validation | A DLL loaded into BOXROOM when no runtime hooks are needed |

## Add new media without inventing a save format

Read BR-BookSystem and BR-Libretro for how a library, physical object and opener fit together. Give the type, each item and any placeables stable identifiers. Keep room-independent lookup in the library; keep current scene references in the session. Return existing projector/TV focus, held visuals and input when a session stops, fails, loses its target, or the room changes. Hiding a renderer during play is not the same as dropping the object or mutating the save.

Design presentation as a fallback chain: use the dedicated model when appropriate, otherwise an existing case. Verify the stock fallback also works in shelf, loose, held and inspect contexts. Record “configured” separately from “runtime tested.” For a native core catalog, a format association or a downloadable DLL is not proof of boot, audio, input or savestate support. Include mismatched-platform and shared-extension cases in the tests.

If the native library already models your content, extend it instead. Boxroom-TV 4 extends native Video and its save identity while adding scan and playback features. MusicEX extends native Albums. A display-claim API is preferable to two mods fighting over the same TV. Validate ownership on normal exit, failure and room transitions.

## Add art or furniture without breaking native placement

For content-only mods, start with a single owned or licensed asset. Set scale and origin, build one catalog entry and exercise place, move, paint and save/reload. Keep the placeable ID when you rename its label. A preview sprite showing up does not prove the prefab can be instantiated. If the object has custom data, make sure the root matched by the loader implements the required save contract.

For a paint or art feature, follow the existing picker/painter path where possible (Skateboard Art, Rainbow Paint Bucket and Platform Icons). Keep the selected asset and its transforms separate from appearance effects. For paper effects, preserve artwork UVs and use a separate normal/detail layer where bends don't read front-on. Check stock artwork, custom artwork, and a room reload with the original source directory unavailable only if you claim independent imported copies.

## Safely change room or library data

Treat **registration, room placements, and cache ownership** as three different questions. A library entry disappearing from the UI does not prove its placed cases are gone. Back up before changing saves. Never match on display title, recursive loose numeric strings, or “everything at (0,0,0).”

Example: deleting a custom game should first preview the exact native ID and affected rooms. Remove its registration and only matching typed Steam placements, preserving other media, furniture and the remaining shelf positions. Remove or archive only recognized per-game cache files not referenced by other content. Never delete original ROMs, executables, source artwork, or unknown files. Back up the index and every affected room before committing, apply atomic replacement per file, and keep a journal or restore path for errors between files. Revalidate the preview before applying; don't silently act on a changed selection. Work offline or at a verified pre-load point so an open room's later autosave cannot resurrect the objects. Test a locked-file failure and show how to restore from backup. Delisted Savior is a public example of validating a staged cache write before replacing the previous entry.

A room link is a different kind of operation. MultiRoom follows normal scene travel; keep link identity independent of names. If you prototype rendering another saved room as scenery, don't call a loader that takes ownership of the active room. Start with render-only visuals, no input, media control, physics or save registration. Measure offset from matching structural anchors and verify it in both directions. If furniture or custom artwork doesn't resolve, document the missing path rather than claiming a full clone.

## Keep logs useful; verify what shipped

- **Default console:** keep actionable warnings/errors. Routine success/progress and native observations belong behind a debug flag or in a dedicated log; no per-frame messages. Don't suppress output globally. Preserve error details privately and redact exported bug reports.
- **Offline tests:** isolate routing, IDs and serialization from Unity where possible. Use synthetic fixtures for saves/cache and fake failure paths. An offline test is not a live UI result.
- **Game smoke test:** record game, loader and dependency versions; test the actual entry point, failure or cancel, room switch, reload and input restoration. Compare a quiet baseline log after one repeatable sequence. Try keyboard/controller when the mod adds a menu or controls.
- **Release test:** build without deployment, verify the exact DLL/ZIP and dependencies, install from the package into a test game when approved, and report installed/runtime-tested status independently. See [BoxMate](BoxMate.md).
