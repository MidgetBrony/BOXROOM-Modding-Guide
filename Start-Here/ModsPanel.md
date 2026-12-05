# Put a button or setting in BOXROOM

[ModsPanel](../ModsPanel.md) gives your mod ready-made controls. Think of it as the parts drawer: you supply the label, what a button does, and what happens to the player's settings. You don't draw a new screen yourself.

- A **setting** is something the player chooses and expects to keep, like a volume level.
- A **menu** is something the player opens to do a job now, like picking a station.
- A **callback** is the code you tell the button to run when someone clicks it.

In the [first mod](First-Mod.md), look for `AddButton` and `RunProject` in `Core.cs`. ModsPanel draws the button; `RunProject` decides what to show. The separate `SaveText` action writes a file. Adding a text box doesn't save what people type by itself.

**Try it:** Type a message, click **Run project**, and then use **Save text**. Close the game and check that it remembers. If you make a menu later, also try closing it with Escape and returning to normal game controls. Try a controller if you say it's supported.

[Exact controls and menu methods](../ModsPanel.md)

## Picture the screen before writing code

```text
My First Mod
  Message / note     [I made this!   ]
  [Save text]        [Run project]
```

The box lets the player type. The first button writes that text to a file. The second button only shows it. Try typing something new and clicking **Run project** but *not* **Save text**, then reopen the game. Which message do you expect to be there? If you chose the last one you saved, you've understood one of the most common mistakes with settings.
