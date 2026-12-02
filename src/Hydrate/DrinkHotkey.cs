using Il2CppInterop.Runtime;
using Il2Cpp;
using Il2CppTLD.IntBackedUnit;
using UnityEngine;
using InputManager = Il2Cpp.InputManager;

namespace Hydrate
{
    // ExtraHotkeysReborn's Drink Water, not a vanilla InputAction: potable supply + UseInventoryItem
    internal static class DrinkHotkey
    {
        internal static void Tick()
        {
            var key = HydrateMod.DrinkKey;
            if (key == KeyCode.None)
                return;
            if (!InputManager.GetKeyDown(InputManager.m_CurrentContext, key))
                return;
            TryDrink();
        }

        private static void TryDrink()
        {
            if (Blocked(out string reason))
            {
                HydrateMod.Debug("drink hotkey ignored: " + reason);
                return;
            }

            var inv = GameManager.GetInventoryComponent();
            var item = inv != null ? inv.GetPotableWaterSupply() : null;
            if (item == null || item.m_WaterSupply == null || item.m_WaterSupply.m_VolumeInLiters <= ItemLiquidVolume.Zero)
            {
                HydrateMod.Debug("drink hotkey: no potable water");
                Fail("NO POTABLE WATER");
                return;
            }

            var pm = GameManager.GetPlayerManagerComponent();
            if (pm == null || !pm.UseInventoryItem(item, false))
            {
                HydrateMod.Debug("drink hotkey: UseInventoryItem failed");
                GameAudioManager.PlayGUIError();
                return;
            }

            HydrateMod.Debug("drink hotkey started");
        }

        // silent in menus and while paused; UseInventoryItem already picks the vanilla thirst amount
        private static bool Blocked(out string reason)
        {
            if (GameManager.m_ActiveScene == "MainMenu" || string.IsNullOrEmpty(GameManager.m_ActiveScene))
            {
                reason = "main menu";
                return true;
            }
            if (GameManager.m_IsPaused)
            {
                reason = "paused";
                return true;
            }
            if (uConsole.IsOn())
            {
                reason = "console";
                return true;
            }
            if (InterfaceManager.IsOverlayActiveImmediate())
            {
                reason = "menu overlay";
                return true;
            }
            if (InterfaceManager.IsPanelEnabled(Il2CppType.Of<Panel_Confirmation>()))
            {
                reason = "confirmation";
                return true;
            }
            if (InterfaceManager.IsPanelEnabled(Il2CppType.Of<Panel_GenericProgressBar>()))
            {
                reason = "busy";
                return true;
            }

            reason = null;
            return false;
        }

        private static void Fail(string message)
        {
            GameAudioManager.PlayGUIError();
            HUDMessage.AddMessage(message, 2f, false, true);
        }
    }
}
