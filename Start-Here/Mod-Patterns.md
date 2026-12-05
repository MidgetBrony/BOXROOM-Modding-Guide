# Decide what kind of mod to make

Start with “I want the player to be able to…” Complete that sentence before choosing a tool.

| Idea | Smallest useful first version |
| --- | --- |
| “I want a settings button.” | Add one button with [ModsPanel](ModsPanel.md). |
| “I want a new piece of furniture.” | Start with one model using Workshop or LocalWorkshop. You may not need code. |
| “I want books that work like shelf items.” | Start with one test book and [MediaAPI](MediaAPI.md). |
| “I want a different case for an existing Steam game.” | Change how that item looks without making a new library entry. |
| “I want an app that prepares files for the game.” | Make a separate tool. It doesn't need to run inside BOXROOM. |
| “I want to change what the game does when I place a poster.” | [Find the existing rule](Reverse-Engineering.md) first. Save this for after the first mod. |

Keep experiments in a room you can afford to lose. Test both what you changed and what should still work. For a shelf feature, that might mean “place one item, remove it, place it again, save, and reopen.” For deletion, never start with an entire library. A library entry, a placed object and the original file are separate things.

[Full patterns for media, artwork, saves, room changes and testing](../Mod-Patterns.md)

## Work through one idea

“I want a crooked poster” could mean a new image with a crooked border, or a normal poster the player can turn. The first is artwork; the second changes how placement works. Try one poster using the normal placement tool first. Write down the exact thing it can't do. Once you have that sentence, you know which row above to start with.
