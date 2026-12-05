# Chapter 1: Make the game show a message

**The win:** You'll click **Run project** in BOXROOM and see a message you typed. You don't have to write any code in this chapter. Using the starter unchanged tells you whether your tools work before you try an edit.

These steps are for the Windows PC with the game installed. [Chapter 0](Before-You-Start.md) shows how to find the game folder and turn on full file names.

## 1. Put the tools in place

| Tool | What it's for | Where to get it |
| --- | --- | --- |
| MelonLoader | Lets BOXROOM load mods | [Official project and setup instructions](https://github.com/LavaGang/MelonLoader) |
| ModsPanel | Adds the settings screen our button will use | [ModsPanel releases](https://github.com/MidgetBrony/ModsPanel/releases) |
| .NET SDK | Turns C# text into a mod file | [Microsoft's .NET download page](https://dotnet.microsoft.com/download) |

Close BOXROOM before installing anything into its folder. If you already use [BoxMate](https://github.com/MidgetBrony/BoxMate), set its game folder to the one you found in Chapter 0. Use its MelonLoader button if the loader is missing. ModsPanel is usually installed as a requirement of other mods; if you don't have it, add `MidgetBrony/ModsPanel` as a source in BoxMate or follow the ModsPanel release instructions. You don't need two copies of anything.

For .NET, choose a **Windows x64 SDK** installer (the lesson was checked using .NET 10). **SDK** is Microsoft's name for the kit that *builds* software. **Runtime** only runs software and isn't enough for this lesson. Install the SDK, then close any PowerShell windows you had open before installing it.

> **Check before going on:** Launch BOXROOM once. Look for **Mods → Mod Settings** and check that `ModsPanel.dll` exists in the game's **Mods** folder. If the loader or ModsPanel isn't working, stop here rather than changing the example. Once the check passes, close BOXROOM.

## 2. Download the practice files

1. Open the [guide's GitHub file list](https://github.com/MidgetBrony/BOXROOM-Modding-Guide). Click the green **Code** button, then **Download ZIP**. You don't need a GitHub account.
2. Press **Windows+E** to open File Explorer, then click **Downloads**. Right-click the downloaded ZIP and choose **Extract All**, then **Extract**. A ZIP is a bundle of files. Extracting makes a regular folder you can edit. Do not work inside the ZIP preview.
3. Open the extracted folder and then **Starter**. Windows might show an extra outer folder with the guide's name; keep opening until you see Starter.
4. Stop when you see **both** `Core.cs` and `FirstMod.csproj`. Keep this window open. It's your workbench.

## 3. Open PowerShell in that folder

PowerShell is a window for typing instructions instead of clicking buttons. It doesn't need to run as administrator for this lesson.

1. In the **Starter** File Explorer window, press **Ctrl+L**, type `powershell`, and press **Enter**. A new window should open. Its prompt should end in something like `\Starter>`. The prompt is printed by PowerShell; you don't type it.
2. Type the line below and press **Enter**. It checks that the SDK is available. It doesn't install anything.

```powershell
dotnet --version
```

> **What you should see:** A version number, such as `10.0.400`. Don't worry if it isn't that exact number. If Windows says `dotnet` isn't recognized, check that you installed the **SDK**, then open a new PowerShell window from Starter.

## 4. Make the DLL

Paste these two lines into PowerShell, **one at a time**. On the first line, swap the example address for the game folder you copied in Chapter 0. Keep the single quotes. If your folder address includes an apostrophe, type that apostrophe twice between the quotes, as in `'D:\Russell''s Games\BOXROOM'`. Leave the second line as written, including the double quotes.

```powershell
$game = 'C:\Games\BOXROOM'
dotnet build .\FirstMod.csproj -c Release "-p:GamePath=$game"
```

- The first line gives the game address a short name, `$game`. A return to the prompt with no message is normal.
- The second line tells .NET to follow the recipe in `FirstMod.csproj` and use that game address. It does **not** copy anything into the game.

> **What you should see:** `Build succeeded.` Open **bin → Release → netstandard2.1** inside **Starter**. Find `Boxroom_FirstMod.dll`. The other files there are not needed for the install.

| If you see this instead | Try this |
| --- | --- |
| Project file does not exist | Open PowerShell from **Starter**, not Downloads or the game folder. |
| Set GamePath to your BOXROOM installation | Repeat the first line using the folder *containing* BOXROOM_Data, not BOXROOM_Data itself. |
| Install compatible MelonLoader / Install ModsPanel | Go back to Step 1. Don't download replacement DLLs from random sites. |
| Some other error | Write down the first error line and [ask for help](Contributing.md). Don't copy a DLL from a failed build. It could be from an earlier attempt. |

## 5. Put the finished file into the game

1. Check that BOXROOM is closed. In the Starter build folder, click **Boxroom_FirstMod.dll** and press **Ctrl+C**.
2. Open your **game** folder, then double-click **Mods**. Press **Ctrl+V**. Only that one DLL should have been copied. Don't move or replace other mods or any file in BOXROOM_Data.
3. Launch BOXROOM. Go to **Mods → Mod Settings → My First Mod**.
4. Type `I made this!` in **Message / note** and click **Run project**. Look for a short pop-up with your words.
5. Click **Save text**, quit and reopen BOXROOM, and check that the field still contains your message. The starter saves it in its own text file, not a room save.

**Can't see My First Mod?** Check that the DLL is inside the game's **Mods** folder. Open `MelonLoader → Latest.log` in Notepad from the game folder and use **Ctrl+F** to look for `Boxroom_FirstMod` or `ModsPanel`. The log is just a list of messages about what happened as the game started.

**Want to undo the install?** Close BOXROOM and move **only** `Boxroom_FirstMod.dll` out of the game's Mods folder. Don't remove the whole Mods folder. The optional text you saved is separate and won't hurt anything if you leave it there.

**Next:** [Chapter 2: Read one line of code and change one button](One-Line-of-Code.md) · [Technical first-mod reference](../First-Mod.md)
