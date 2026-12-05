# Chapter 3: Make a button count clicks

**The win:** Click the button three times and see **Clicks: 1**, **Clicks: 2**, then **Clicks: 3**. Close the game and reopen it. The count starts over. You'll learn why.

Work in the same Starter project. If you'd like a safety copy before editing, close Notepad, right-click your Starter folder in File Explorer, choose **Copy**, then paste the copy into a separate practice folder. Keep just one version of the DLL installed.

## 1. Give the mod somewhere to remember a number

Open **Core.cs**. Find this line near the top:

```csharp
private string ConfigPath;
```

Leave it there. Put this on the next line:

```csharp
private int Clicks = 0;
```

Think of **Clicks** as a labeled box that holds a number. **int** means it holds a whole number, not text. **= 0** puts zero in the box at the start. We put this line outside the buttons' actions so the same box is used for every click.

## 2. Change the action the button runs

Find **private void RunProject()**. It is followed by braces (`{` and `}`) with the old instruction inside. Replace that small block only. Don't replace the line that ends in `RunProject);` or the whole file.

```csharp
private void RunProject()
{
    Clicks = Clicks + 1;
    ModsUi.ShowToast("Clicks: " + Clicks);
}
```

- The first line inside the braces means “take the old number, add one, and put the answer back.”
- The next means “show the words Clicks: followed by the current number.”
- You can leave the old button label or rename it to **Count a click** using [Chapter 2](One-Line-of-Code.md). Clear labels help players guess what will happen.

## 3. Try it and make a prediction

Save. [Build and replace your DLL with BOXROOM closed](First-Mod.md#4-make-the-dll). Open BOXROOM and click the button three times. Then close and reopen the game and click once.

> **What should happen:** 1, 2, 3, then 1 after reopening. The mod never wrote the number to a file. **Save text** still saves only the message field, not the count.

If you get `The name 'Clicks' does not exist`, check Step 1 and make sure both places use a capital C. If you get 1 every time, make sure the `private int Clicks = 0;` line is beside `ConfigPath`, not inside `RunProject`.

**Undo it:** Restore the copied Starter files or move your DLL out of the game's Mods folder with the game closed. The click count didn't change any room saves.

**Next:** [Pick a small project](Beginner-Projects.md). You now know the difference between a label, an action, a value in memory, and a value saved to a file.
