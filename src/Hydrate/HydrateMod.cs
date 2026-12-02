using Il2Cpp;
using Il2CppTLD.IntBackedUnit;
using MelonLoader;
using UnityEngine;

namespace Hydrate
{
    internal class HydrateMod : MelonMod
    {
        internal static bool Enabled => Settings.settings == null || Settings.settings.Enable;
        internal static bool ShowNonPotable => Settings.settings != null && Settings.settings.ShowNonPotable;
        internal static bool DebugEnabled => Settings.settings != null && Settings.settings.Debug;
        internal static KeyCode DrinkKey => Settings.settings != null ? Settings.settings.DrinkKey : KeyCode.None;

        public override void OnInitializeMelon()
        {
            Settings.OnLoad();
        }

        public override void OnUpdate()
        {
            ConflictCheck.Tick();
            DrinkHotkey.Tick();
        }

        public override void OnLateUpdate()
        {
            Patches.Tick();
        }

        public override void OnGUI()
        {
            RemainingLabel.OnGUI();
        }

        internal static void Debug(string message)
        {
            if (DebugEnabled)
                MelonLogger.Msg(message);
        }

        // remaining backpack water after a drink, using the same units string as the vanilla DRANK banner
        internal static string RemainingText()
        {
            var inv = GameManager.GetInventoryComponent();
            string text = Line("POTABLE WATER LEFT", Volume(inv.GetPotableWaterSupply()));
            if (ShowNonPotable)
                text += "\n" + Line("NON-POTABLE WATER LEFT", Volume(inv.GetNonPotableWaterSupply()));
            return text.ToUpperInvariant();
        }

        private static ItemLiquidVolume Volume(GearItem supply)
        {
            return supply.m_WaterSupply.m_VolumeInLiters;
        }

        private static string Line(string label, ItemLiquidVolume volume)
        {
            return label + ": " + IntBackedUnitExtensions.ToFormattedStringWithUnitsNoOunces(volume, 2u);
        }
    }
}
