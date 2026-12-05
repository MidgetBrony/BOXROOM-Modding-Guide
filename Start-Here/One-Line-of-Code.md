# Chapter 2: Change one button

**The win:** The same button will still show a message, but you'll see your own label on it. If you haven't run the original mod yet, [do Chapter 1 first](First-Mod.md). You can still read this part without installing anything.

## Read the line

In your **Starter** folder, right-click **Core.cs**, choose **Open with → Notepad**, and press **Ctrl+F**. Look for **Run project**. You should find this line:

```csharp
.AddButton("run", "Try the current project", "Run project", RunProject);
```

Read it as “add a button with these four pieces.” The commas separate the pieces.

| What you see | What it means |
| --- | --- |
| `"run"` | The button's name inside the code. Leave it alone. |
| `"Try the current project"` | The words that describe what the button is for. |
| `"Run project"` | The words on the button the player clicks. |
| `RunProject` | The action to run on click. It's not quoted because it isn't words to print. |

The punctuation is part of the recipe. In this exercise, you're changing only the words inside one pair of quotes.

## Make the change

With BOXROOM closed, change the line you found to this:

```csharp
.AddButton("run", "Try the current project", "Show my message", RunProject);
```

1. Press **Ctrl+S** in Notepad. If it asks for a file name, make sure you're saving back to **Core.cs** in **Starter**, not making a new `.txt` file.
2. Go back to the **Starter** PowerShell window. Press **Up Arrow** to recall the build command from Chapter 1, then **Enter**. If you closed the window, [open another and run both lines again](First-Mod.md#4-make-the-dll).
3. Wait for **Build succeeded**. Copy the new **Boxroom_FirstMod.dll** from the same build folder. Paste it into the game's **Mods** folder. Choose **Replace the file in the destination** only if Windows names your **Boxroom_FirstMod.dll**.
4. Open the game. Go to **Mods → Mod Settings → My First Mod**. Check that the button says **Show my message**. Click it to confirm it still shows the words you typed.

**Think before you check:** Will this change the text in the message box? No. You changed the button label, not the saved message or the action.

## If you get stuck

- **Notepad saved, but the game still has the old label:** Saving only changes the editable file. You still need to build the DLL, replace your old copy, and reopen the game. Check that you edited the same Starter folder you built.
- **A red error says a quote or comma is missing:** Compare your line to the example. Paste the complete line if needed. Use straight double quotes, not the curly quotes a word processor might add.
- **You want to get back to the original:** Restore the old line shown above. Build and replace the DLL again, or move your DLL out of Mods to disable the lesson.

**Next:** [Chapter 3: Make a button count clicks](Click-Counter.md). This time you'll change what it does, not just what it says.
