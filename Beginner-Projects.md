# Pick your first BOXROOM mod

> New to this? Start with the [plain-English version](Start-Here/Beginner-Projects.md).

Choose one small project, make its first version work, and publish it under your name. These are learning ideas, not a claim that the features are absent from every existing mod. Check the community's current projects before advertising yours as new.

Start with [Make your first mod](First-Mod.md). It includes a buildable project, a settings entry point and a saved text value. No project here requires a new custom media type or a custom 3D model.

| Project | First result | What you learn | Starting difficulty |
| --- | --- | --- | --- |
| [Room Welcome Message](Projects/Welcome.md) | A saved greeting after entering a game scene | Scene lifecycle and readiness | Beginner |
| [Random Game Picker](Projects/Random-Game.md) | Display one randomly chosen Steam game | Library lookup and empty states | Beginner |
| [Personal Room Notes](Projects/Notes.md) | Save and reopen a short personal note | Configuration and persistence | Beginner |
| [Room Collection Counter](Projects/Counter.md) | Count loaded media marked as placed | Model state and filtering | Beginner |
| [Favourite Games Picker](Projects/Favourites.md) | Save and select favourite game IDs | Persistent identity and missing items | Beginner–intermediate |
| [Reading Dice](Projects/Reading-Dice.md) | Pick from an existing custom media library | Consuming MediaAPI registrations | Beginner–intermediate |
| [Inspect Object Details](Projects/Object-Details.md) | Show a looked-at object's name and ID | Input context and native tools | Intermediate |

**Good first choices:** Personal Room Notes if you want the smallest change; Random Game Picker if you want to use game data; Room Welcome Message if you want something to happen automatically.

## A manageable way to work

1. Run the unchanged starter first.
2. Pick one recipe and read its “Finished when” checks before coding.
3. Change one behavior, build, and test it in-game.
4. Handle the empty/not-ready case as well as the successful case.
5. Finish that version before adding optional features.

If you ask for help, include the project name, the step, expected behavior, actual behavior and the relevant log error. A screenshot of the visible problem is useful; a build-success message does not explain a gameplay issue.

## How to claim an idea

Post which first version you want to make, then share a small screenshot or clip when it works. You can use these as independent projects; contributing to the SDKs is not a prerequisite. Agree with any other interested author about collaborating or making separate variations.

## Related guides

- [ModsPanel](ModsPanel.md): controls, settings persistence and gameplay menu lifecycle.
- [MediaAPI](MediaAPI.md): accessing registered custom libraries.
- [Game integration](Game-Integration.md): native interfaces and source locations.
- [BoxMate](BoxMate.md): getting the finished package to players.

The native source reference is the supplied August 2026 export. Check compatibility against your installed game. The project's scope matters: “room” can mean a loaded save, a scene, or a separate physical room inside a layout; each recipe says which it implements.
