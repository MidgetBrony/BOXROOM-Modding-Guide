# Make your first BOXROOM mod

> New to this? Start with the [plain-English version](Start-Here/First-Mod.md).

Build a small mod that adds a **My First Mod** settings section. Type a message, save it, and press **Run project** to display it in BOXROOM. Then choose a project from [Pick your first mod](Beginner-Projects.md).

You need basic C#: fields, methods, conditions and lists. You do not need to understand every game system before starting.

## What you are building

Expected layout, shown as a text mockup rather than an in-game screenshot:

```text
Mods > Mod Settings

My First Mod
Message / note       [Hello from my first BOXROOM mod!]
Keep this text after restarting              [Save text]
Try the current project                    [Run project]
```

The mod uses ModsPanel to draw these controls. It stores its text in its own file. It does not modify the game's room saves.

## 1. Prepare your tools

You need your own BOXROOM installation, compatible MelonLoader, ModsPanel, and a .NET SDK capable of building `netstandard2.1`. An editor such as Visual Studio or VS Code is sufficient. Use the game's installed assemblies as build references.

Install ModsPanel using BoxMate or its release package. Launch BOXROOM once through MelonLoader and confirm Mod Settings appears. Close the game before replacing mod files.

The included [Starter project](Starter/FirstMod.csproj) contains:

| File | Purpose |
| --- | --- |
| `Core.cs` | The mod, settings registration and saved message. |
| `FirstMod.csproj` | Compiler settings and local DLL references. |
| `Directory.Build.user.props.example` | Example private game-path configuration. |
| `.gitignore` | Excludes local paths and build output from source control. |

Copy the complete Starter folder somewhere you want to work. Keep an unchanged copy if you want to try several projects. If you're working with an AI coding agent, optionally copy [AGENTS.md](AGENTS.md) to the root of the copied project (beside `FirstMod.csproj`). It tells the agent how to verify game references, protect saves, and avoid deploying without your approval.

## 2. Point it at your game

Copy `Directory.Build.user.props.example` to `Directory.Build.user.props`. Edit `GamePath` to the directory containing `BOXROOM.exe` and `BOXROOM_Data`.

```xml
<Project>
  <PropertyGroup>
    <GamePath>C:\Games\BOXROOM</GamePath>
  </PropertyGroup>
</Project>
```

Replace the example path. XML paths containing an ampersand must write it as `&amp;`. By default the project references `Mods/ModsPanel.dll` and `MelonLoader/net35/MelonLoader.dll` within that installation. If your loader uses a different layout, inspect and adjust its reference instead of copying a random DLL into that path.

The project uses `Private=false` for game and SDK references. Those DLLs stay out of your mod's build output.

## 3. Build it

Open a terminal in the Starter folder:

```powershell
dotnet build FirstMod.csproj -c Release
```

The result is `bin/Release/netstandard2.1/Boxroom_FirstMod.dll`. This project has no automatic deployment target: building does not overwrite anything in BOXROOM.

If the command is unavailable, install/configure a .NET SDK. If a local reference is missing, correct the game path and confirm the loader and ModsPanel are installed. Read the first build error before chasing later errors that may be consequences of it.

## 4. Install and try it

1. With BOXROOM closed, copy **only your built `Boxroom_FirstMod.dll`** into the game's Mods folder.
2. Launch BOXROOM and open Mods → Mod Settings.
3. Find **My First Mod**, change the message, and press **Run project**.
4. Press **Save text**, quit, restart, and verify your text remains.
5. If the section is missing, inspect `MelonLoader/Latest.log` for the starter's registration message and dependency errors.

The text file is `UserData/Boxroom-FirstMod/message.txt` under MelonLoader's user-data directory. Editing the field changes memory; pressing Save writes the file. This distinction is intentional and makes persistence easy to follow.

## 5. Understand the small pieces

`OnInitializeMelon()` loads configuration and registers the UI. The getters let ModsPanel read your current values; setters update your fields. `SaveText()` owns persistence and reports failures. `RunProject()` is the method you will replace in most recipes. `OnDeinitializeMelon()` removes the settings section.

`MelonInfo` supplies the mod's identity. `MelonGame` targets BOXROOM. `MelonAdditionalDependencies("ModsPanel")` declares the loader dependency. The settings `OwnerId` prevents your section from being confused with another mod's section.

Before distributing your own variation, change the assembly name, author, mod name, namespace/type references, owner ID and user-data folder consistently. Do not install two different projects still named `Boxroom_FirstMod.dll` and expect them to coexist.

## 6. Choose one project

Open [the beginner project list](Beginner-Projects.md). Each recipe names its starting method, describes the first version, gives implementation steps, and lists checks before release. Some are direct method replacements; others introduce a new data structure or lifecycle hook as the learning exercise.

Keep the first version small. A random picker is useful before it has artwork, filters or launching. A notes mod is useful before it supports a different note in every room.

## Beyond settings

Use [Mod Patterns](Mod-Patterns.md) and the [source index](Mod-Examples.md) to choose between content, media, interaction patches and companion tools. If you need to understand a native method or prefab, use [Reverse Engineering](Reverse-Engineering.md) before patching it.

## Ready for a release?

Follow [BoxMate packaging](BoxMate.md): put your DLL under `Mods/` in a ZIP, declare ModsPanel in your manifest, publish a versioned GitHub release and include a checksum. Do not ship your game-path configuration, game assemblies or the player's saved message file. Let your mod create user data when needed.

## Validation status

The unchanged starter built successfully with zero warnings and zero errors against locally installed BOXROOM/MelonLoader assemblies and the inspected ModsPanel SDK. Build validation does not establish in-game behavior. The settings layout above is a mockup; the install/restart checks are for the author to perform on their game version. Recipe snippets are source-guided exercises unless a page explicitly states additional validation.
