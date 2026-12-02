using System;
using System.IO;
using ModSettings;
using UnityEngine;

namespace Hydrate
{
    internal class HydrateSettings : JsonModSettings
    {
        // keep the json next to the dll in Mods/Hydrate instead of the Mods root
        public HydrateSettings() : base(Path.Combine("Hydrate", "Hydrate")) { }

        [Section("Display")]
        [Name("Show remaining water")]
        [Description("After you drink, shows how much potable water is still in your pack at the top of the screen, like POTABLE WATER LEFT: 1.25 L.")]
        public bool Enable = true;

        [Name("Show non-potable water")]
        [Description("Adds a second line for non-potable water, like NON-POTABLE WATER LEFT: 0.50 L.")]
        public bool ShowNonPotable = false;

        [Name("Debug log")]
        [Description("Writes drink and label diagnostics to the MelonLoader log. Leave this on if the line doesn't appear, and include MelonLoader/Latest.log when you report it.")]
        public bool Debug = false;

        [Section("Hotkey")]
        [Name("Drink key")]
        [Description("Press this key to drink potable water from your pack, in the same amount vanilla would give you from inventory. Unbound by default, so pick a key that isn't already in use.")]
        public KeyCode DrinkKey = KeyCode.None;

        protected override void OnConfirm()
        {
            base.OnConfirm();
            ConflictCheck.CheckNow("settings confirm");
        }
    }

    internal static class Settings
    {
        internal static HydrateSettings settings;

        public static void OnLoad()
        {
            string dir = Path.Combine(MelonLoader.Utils.MelonEnvironment.ModsDirectory, "Hydrate");
            Directory.CreateDirectory(dir);
            try
            {
                settings = new HydrateSettings();
            }
            catch (Exception e)
            {
                // an unreadable json would leave us with no settings, so start fresh
                MelonLoader.MelonLogger.Warning("Couldn't read Hydrate.json, resetting to defaults: " + e.GetBaseException().Message);
                File.Delete(Path.Combine(dir, "Hydrate.json"));
                settings = new HydrateSettings();
            }
            settings.AddToModSettings("HYDRATE!");
        }
    }
}
