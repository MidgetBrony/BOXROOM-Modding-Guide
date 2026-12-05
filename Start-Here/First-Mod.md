# Your first BOXROOM mod, one step at a time

**The result:** A button named **Run project** shows a small message in BOXROOM. You'll change the button's label in code and see your own label in the game.

The Windows steps below use PowerShell, a place to type commands. Copy only the lines in each command box. Press **Enter** after pasting. The [technical first-mod guide](../First-Mod.md) has the same project with more details.

## 1. Get the tools and check that the game is ready

- **BOXROOM** is the game. In Steam, right-click it and choose **Manage → Browse local files**. Keep that window open. The folder should contain `BOXROOM.exe` and `BOXROOM_Data`. You'll need the folder address, not the address of either file.
- **[MelonLoader](https://github.com/LavaGang/MelonLoader)** lets BOXROOM load extra code. Follow its install instructions for your BOXROOM build. **[ModsPanel](https://github.com/MidgetBrony/ModsPanel)** supplies the settings screen. Install it with BoxMate or follow the instructions on the ModsPanel project page. Start BOXROOM once and check that you can open **Mods → Mod Settings**, then close the game. If that check fails, fix the setup before editing code.
- **[The .NET SDK](https://dotnet.microsoft.com/download)** contains the tool that turns C# text into a file the game can run. Install an **SDK**, not just a **Runtime**. Open Windows PowerShell from Start and run:

```powershell
dotnet --version
```

If it prints a version, you're ready. If Windows doesn't recognize the command, check that you installed the SDK, then close and reopen PowerShell.

## 2. Download the example

1. Go to the [guide repository's file list](https://github.com/MidgetBrony/BOXROOM-Modding-Guide). Use the branch dropdown to choose the branch you're reading, then choose **Code → Download ZIP**.
2. In File Explorer, right-click the ZIP and choose **Extract All**. Open the extracted folder, then open **Starter**. Check that you can see `FirstMod.csproj` and `Core.cs`. The project file tells .NET how to build; `Core.cs` is the text you'll edit.
3. Click the address bar in that Starter folder, type `powershell`, and press **Enter**. This opens a window in the right folder. You don't need to type a separate command to move there.

## 3. Build the unchanged example

In the next command, replace only `C:\Games\BOXROOM` with the game folder address from Steam. Keep the quotes. Then paste the two lines into that PowerShell window.

```powershell
$game = 'C:\Games\BOXROOM'
dotnet build .\FirstMod.csproj -c Release "-p:GamePath=$game"
```

**Build** means turn your source text into a `.dll`, the file the mod loader runs. This command won't copy anything into your game. Look for **Build succeeded**. If the command can't find the project, open PowerShell from **Starter** again. If it can't find BOXROOM, MelonLoader, or ModsPanel, check the address and Step 1. If there's another error, read or copy the first error line before changing anything else.

## 4. Install it and try the button

1. With BOXROOM closed, open `bin → Release → netstandard2.1` inside Starter. Copy **only** `Boxroom_FirstMod.dll` into the game folder's **Mods** folder. Leave the other files alone.
2. Launch BOXROOM. Go to **Mods → Mod Settings → My First Mod**. Type a short message and use **Run project**. You should see it in a small pop-up.
3. Try **Save text** and restart once. Your message should still be there. This example stores text in its own file, not in a room save.

Can't find **My First Mod**? Check that the DLL is in **Mods**, not alongside `BOXROOM.exe`. In the game folder, open `MelonLoader\Latest.log` in Notepad and search for `Boxroom_FirstMod` or `ModsPanel`. The log is a text record of what the loader tried to do.

## 5. Change one thing and see it work

1. Close BOXROOM. In **Starter**, right-click `Core.cs` and open it in Notepad or a code editor. Find the line with `"Run project"`.
2. Replace just that quoted text with `"Show my message"`. Leave the quotes, commas, and the unquoted `RunProject` alone. The quoted words are the button label. `RunProject` after the label is the name of the block of code the button runs.
3. Save the file. In the same Starter PowerShell window, run the build command again. If you closed the window, run both lines from Step 3.
4. Replace the old copy of `Boxroom_FirstMod.dll` in **Mods**. Open the game and look for **Show my message**. Click it to check that the button still works. That's your first code edit.

**Undo it:** Close the game and move your `Boxroom_FirstMod.dll` out of **Mods**. That disables this example. Don't remove MelonLoader, ModsPanel, or anyone else's files.

**Next:** [Pick one small project](Beginner-Projects.md) or [learn how the button is connected](ModsPanel.md).
