# How BOXROOM remembers what you did

Think about putting a game case on a shelf. The game first figures out what you're pointing at. It checks whether the item fits. Then it shows the case, remembers which game it is and records where it went. Those aren't all the same job.

| What you see | What the game needs to know |
| --- | --- |
| A poster in the catalog | Its name, preview picture and which object to create |
| A case on a shelf | Its item ID and which shelf space it belongs in |
| A room after restarting | The room layout, placed objects and their positions |
| A menu that's open | Which controls belong to the menu instead of the room |

A **save** is what survives closing the game. Something showing correctly on screen once does not prove it will come back next time. Use a throwaway room for experiments and keep a copy before changing data. If you just want to add a settings button, [use ModsPanel](ModsPanel.md) instead of changing the game menu itself.

[Map of the relevant game systems](../Game-Integration.md). That map uses an older game snapshot; check your installed version before relying on names or fields.
