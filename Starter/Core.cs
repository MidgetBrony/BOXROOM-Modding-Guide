using System;
using System.IO;
using MelonLoader;
using MelonLoader.Utils;
using ModsPanel;

[assembly: MelonInfo(typeof(Boxroom_FirstMod.Core), "BOXROOM First Mod", "0.1.0", "Your Name", null)]
[assembly: MelonGame("NestedLoop", "BOXROOM")]
[assembly: MelonAdditionalDependencies("ModsPanel")]

namespace Boxroom_FirstMod
{
    public sealed class Core : MelonMod
    {
        private const string OwnerId = "example.yourname.boxroom.firstmod";
        private string Text = "Hello from my first BOXROOM mod!";
        private string ConfigPath;

        public override void OnInitializeMelon()
        {
            ConfigPath = Path.Combine(MelonEnvironment.UserDataDirectory, "Boxroom-FirstMod", "message.txt");
            try
            {
                if (File.Exists(ConfigPath)) Text = File.ReadAllText(ConfigPath);
            }
            catch (Exception error)
            {
                LoggerInstance.Warning("Could not read the saved message: " + error.Message);
            }

            ModsPanelApi.RegisterSection(OwnerId, "My First Mod", 200)
                .Clear()
                .AddText("text", "Message / note", () => Text, value => Text = value)
                .AddButton("save", "Keep this text after restarting", "Save text", SaveText)
                .AddButton("run", "Try the current project", "Run project", RunProject);
            LoggerInstance.Msg("Registered My First Mod. Open Mods > Mod Settings to try it.");
        }

        private void SaveText()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
                File.WriteAllText(ConfigPath, Text ?? string.Empty);
                ModsUi.ShowToast("Text saved.");
            }
            catch (Exception error)
            {
                LoggerInstance.Error("Could not save the text: " + error.Message);
                ModsUi.ShowToast("Could not save. Check the MelonLoader log.");
            }
        }

        private void RunProject()
        {
            ModsUi.ShowToast(string.IsNullOrWhiteSpace(Text) ? "Enter a message first." : Text);
        }

        public override void OnDeinitializeMelon()
        {
            ModsPanelApi.UnregisterSection(OwnerId);
        }
    }
}
