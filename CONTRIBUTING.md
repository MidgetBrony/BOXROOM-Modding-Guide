# Contributing

> New to this? Start with the [plain-English version](Start-Here/Contributing.md).

Help another person get their first BOXROOM mod working. Useful contributions include correcting a method name, explaining a confusing setup step, documenting an error you resolved, or adding a small beginner recipe.

## Report a problem

Open an issue with the guide/page name, the step you followed, expected behavior, actual behavior, and relevant build or MelonLoader errors. Include your game, loader and SDK versions where known. Remove credentials and personal information from logs before sharing them.

## Suggest a documentation change

Keep the change focused and identify the SDK source or game snapshot supporting it. Distinguish compilation checks from in-game tests. Do not describe a prototype as fully tested when only its build has been checked.

Beginner recipes should state the first version's outcome, required dependencies, starting file/method, steps, completion checks and optional later work. Mark incomplete snippets as fragments and explain the fields or helpers they expect.

## Starter project

Build the unchanged starter using the first-mod guide. Do not commit local game paths, generated bin/obj folders, SDK/game DLLs or your own configuration files. When changing the starter, state whether you tested its settings, save/restart behavior and error handling in-game.

## Source references

For a new native hook, include the installed version and exact declaring type/signature, what you verified with decompilation, and what you actually observed in a disposable test room. Use [the inspection workflow](Reverse-Engineering.md). Add reviewed public projects to the [example index](Mod-Examples.md), not private checkout paths.

Contribute explanations, small integration examples and source locations. Do not upload exported game implementations, game assemblies, artwork or other assets to this documentation repository.
