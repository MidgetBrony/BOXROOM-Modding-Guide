# Pack your mod so other people can install it

**BoxMate** is an app that installs BOXROOM mods and updates. **MelonLoader** runs the mod after BOXROOM starts. They're different jobs. You don't need to publish anything to finish the [first mod](First-Mod.md).

When you're ready to share:

1. Check that your own build runs. A typical ZIP puts the mod under `Mods/YourMod.dll` inside the ZIP, not under `ExtraFolder/Mods/`.
2. List anything your mod needs, such as ModsPanel. That's a **dependency**. Let BoxMate install the required version rather than stuffing somebody else's DLL into your ZIP.
3. Use the [BoxMate example](../BoxMate.md#complete-mod-example) to make a `manifest.json`. It's a small text file that tells BoxMate your mod's ID, where to find it, and what it needs.
4. The full guide explains the **checksum**. It's a fingerprint for a file: checking it tells BoxMate whether the downloaded ZIP is the same file you packaged.
5. Test the exact ZIP someone else will download. Check that they can install it and actually use the feature, not just see its name in the list.

Don't include BOXROOM's files, your real saves, account details or other people's artwork. A GitHub release can be used with BoxMate without adding it to the main catalog. Follow the full guide when you're ready to publish.

[Manifest template, ZIP layouts and release checklist](../BoxMate.md)

## Try a package check without publishing

Open a test ZIP in File Explorer and look at the first level. Ask “If this were unpacked into the game's folder, would my DLL land inside Mods?” A common first mistake is zipping the entire project. You should not see `Core.cs` or `bin` in the install ZIP. Checking the ZIP is separate from uploading it. You can stop here.
