# Chapter 0: Find your way around

**Do this first:** Open File Explorer and find BOXROOM's folder. No downloads, code, or changes to the game in this chapter. On your phone? Read along and do the clicks later at your PC.

## Meet the two folders

We're going to use two places. Think of one as a workbench and the other as where the finished piece goes.

```text
YOUR WORKBENCH                         THE GAME
A folder named Starter                 The folder Steam opens for BOXROOM
  Core.cs            editable text       BOXROOM.exe       starts the game
  FirstMod.csproj    build recipe        BOXROOM_Data      game files, leave alone
  bin               appears later       Mods              where the finished mod goes
```

A **folder** holds files. An **address** (also called a path) tells Windows where a folder is. For example, `C:\Games\BOXROOM` means “on the C drive, in Games, inside the BOXROOM folder.” Your address probably looks different. That is fine; never move the game to make it match an example.

## Find the game folder

1. Open **Steam → Library**. Right-click **BOXROOM** in the game list.
2. Click **Manage → Browse local files**. A File Explorer window should open.
3. Look for the **BOXROOM_Data** folder. You should also see **BOXROOM.exe**, or **BOXROOM** if Windows is hiding part of the file name. If the folder at the top has a different name from BOXROOM, that's okay. The items inside tell you whether you're in the right place.
4. Click the address bar at the top, or press **Ctrl+L**. The address turns into text. Press **Ctrl+C** to copy it. Open Notepad from Start and press **Ctrl+V** to paste it somewhere you can find again. Don't share it if it contains your own name.

> **You'll know it worked when:** You can point to BOXROOM_Data and have the address of the folder that *contains* it. Double-clicking inside BOXROOM_Data takes you one level too far.

## Make Windows show full file names

A **file extension** is the part after the final dot, like `.exe`, `.txt` or `.cs`. On Windows 11, click **View → Show → File name extensions** in File Explorer. On Windows 10, open the **View** tab and check **File name extensions**. You can now tell `Core.cs` from `Core.cs.txt`. This changes what Explorer shows, not your files.

## Three words you'll see again

- **Mod:** an add-on. The game can run with or without the small example we're making.
- **Source code:** the editable instructions. We'll open one C# file in Notepad. C# is the name of the language, said “C sharp.”
- **Build:** turn those instructions into a `.dll` the game can load. Saving in Notepad doesn't rebuild it. Building doesn't install it. Those are separate steps.

**Next:** [Chapter 1: Set up and run the starter](First-Mod.md). If you'd rather see what a line of code looks like before installing anything, skip ahead to [How to read one line of C#](One-Line-of-Code.md#read-the-line).
