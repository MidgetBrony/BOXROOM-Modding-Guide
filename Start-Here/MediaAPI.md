# Add media people can put on shelves

BOXROOM needs to know two different things about a book or game: **which item it is** and **what it looks like**. A new cover should not turn a saved item into a different item.

- Want to show physical books from a new library? [BR-MediaAPI](../MediaAPI.md) helps connect the library to shelves, pickup and inspection.
- Want an existing game to look like a cartridge? Keep the same game entry. Change only its appearance.
- Want to play video in a way the current game already understands? Start by checking what BOXROOM's video system already does, instead of inventing a second kind of video.

An **ID** is a name or number used by code to identify something even when the title changes. Don't use “the third item in the list” or a display name as a permanent ID. If the list is sorted differently tomorrow, that could load the wrong thing.

Start by learning with one item and an existing case. Check it on a shelf, in your hand and in the inspect screen. Quit and load the room again. If it builds but can't be picked up, it isn't finished.

[Exact library, case and ID rules](../MediaAPI.md)

## Try it with two imaginary books

Write “Book 1: Red cover” and “Book 2: Blue cover” on paper. Now imagine repainting Book 1 blue. Do you have a new book, or the same book with a blue cover? It is the same book. BOXROOM should keep “Book 1” on the shelf even if both covers are now blue. That's why the [technical guide](../MediaAPI.md) splits the item from the picture.

You don't have to write a new library to learn this. Look at one stock game in BOXROOM, inspect it, and note what stays the same when you put it down. Make any experiments in a room you can afford to lose.
