# Get help from a coding assistant

You can do the first lesson without AI. If you do use a coding assistant, give it a small job you can check in the game.

1. Make a separate folder for your mod. Copy the whole `Starter` folder there if you're using the first lesson.
2. Optionally copy [AGENTS.md](../AGENTS.md) next to `FirstMod.csproj`. If your assistant supports that file, it can read it for project rules. It isn't code, and it doesn't give the assistant permission to install or publish anything.
3. Start with a request like this:

> I'm new to C#. Show me which line makes the Run project button's label. Change only that label to Show my message. Explain the change, build it, and don't install it or change my room saves. Tell me what to check in BOXROOM.

Ask the assistant to show the old and new line. If it says the build passed, that means the code compiled, not that it tested the button in the game. Don't send it account keys, real saves, or files from the game when a short error message will do.

[The copyable project instructions](../AGENTS.md)

## If it changes too much

Stop before copying anything into the game. Ask: “Which files did you change? Show me only the line that changes the label.” Compare its answer to the [before and after lines](One-Line-of-Code.md). If you're not sure what a change does, keep the working copy and try the edit in a separate folder.
