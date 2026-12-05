# Look inside BOXROOM without changing it

Sometimes you want to know: “What tells a poster to turn toward the wall?” Running the game shows the effect, but not the rule behind it. **Reverse engineering** here means reading what your own installed copy does so you know where a mod might fit. You don't need to do it for the first mod.

## A first look with ILSpy

1. In Steam, right-click BOXROOM and choose **Manage → Browse local files**.
2. In the Windows build covered by this guide, open **BOXROOM_Data → Managed** and find `Assembly-CSharp.dll`. If it's not there, stop and check the [full walkthrough](../Reverse-Engineering.md#1-identify-the-exact-game-build-and-runtime). Don't download a replacement game file.
3. Open the file in [ILSpy](https://github.com/icsharpcode/ILSpy), a tool that shows a readable approximation of the code inside. Opening it doesn't edit the file.
4. Find `ObjectPlacer`, then select `UpdatePlacement`. The first name is the part of the game that handles placement. The second is one action in that part. Look for `GetWallAlignedRotation`: that's a clue about where to read next. You're done with this exercise when you can find those names, even if the rest still looks like gibberish.

The full guide shows how to check which version you inspected, follow who calls an action, and decide whether a mod needs to change that behavior. Keep the game's code, files and artwork local. Share your notes and your own code, not the game's files.

[Full walkthrough, including command-line steps](../Reverse-Engineering.md)

> **Stop point:** If opening ILSpy is the first time you've looked inside any program, finding those names is a complete first exercise. You don't need to change the game, run commands, or learn Unity today.
