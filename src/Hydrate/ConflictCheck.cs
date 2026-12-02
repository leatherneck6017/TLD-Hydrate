using System.IO;
using System.Text.RegularExpressions;
using Il2Cpp;
using Il2CppRewired;
using MelonLoader;
using UnityEngine;
using InputManager = Il2Cpp.InputManager;

namespace Hydrate
{
    // warn when the drink KeyCode is already used in the Rewired keyboard map or ExtraHotkeysReborn
    internal static class ConflictCheck
    {
        private static bool s_checked;
        private static KeyCode s_checkedKey;

        internal static void Tick()
        {
            var key = HydrateMod.DrinkKey;
            if (s_checked && s_checkedKey == key)
                return;
            if (key != KeyCode.None && !Ready())
                return;
            CheckNow(s_checked ? "preference changed" : "load");
        }

        // first successful check is on load (Rewired usually isn't ready in OnInitializeMelon)
        internal static void CheckNow(string why)
        {
            var key = HydrateMod.DrinkKey;
            if (key == KeyCode.None)
            {
                s_checked = true;
                s_checkedKey = KeyCode.None;
                return;
            }
            if (!Ready())
            {
                // confirm can land before Rewired is up; Tick will retry
                s_checked = false;
                return;
            }
            s_checked = true;
            s_checkedKey = key;
            Warn(key, why);
        }

        internal static void Warn(KeyCode key, string why)
        {
            var conflicts = new List<string>();
            try
            {
                CollectVanilla(key, conflicts);
            }
            catch (Exception ex)
            {
                HydrateMod.Debug("vanilla bind check failed: " + ex.Message);
            }
            if (TryExtraHotkeysDrink(out var ehrKey) && ehrKey == key)
                conflicts.Add("ExtraHotkeysReborn Drink Water");

            if (conflicts.Count == 0)
            {
                HydrateMod.Debug("drink key " + key + " has no known conflicts (" + why + ")");
                return;
            }

            string named = string.Join(", ", conflicts);
            MelonLogger.Warning("Drink key " + key + " is already bound to: " + named + " (" + why + ")");

            if (GameManager.m_ActiveScene != "MainMenu" && !string.IsNullOrEmpty(GameManager.m_ActiveScene))
                HUDMessage.AddMessage(("DRINK KEY ALREADY BOUND: " + named).ToUpperInvariant(), 3f, false, true);
        }

        private static bool Ready()
        {
            return ReInput.isReady && InputManager.m_InputSystem != null && InputManager.m_InputSystem.m_Player != null;
        }

        private static void CollectVanilla(KeyCode key, List<string> conflicts)
        {
            var maps = new Il2CppSystem.Collections.Generic.List<ControllerMap>();
            InputManager.m_InputSystem.m_Player.controllers.maps.GetAllMaps(maps);
            foreach (var map in maps)
            {
                if (map == null)
                    continue;
                string cat = ReInput.mapping.GetMapCategory(map.categoryId)?.name;
                foreach (var em in map.GetElementMaps())
                {
                    if (em == null || !em.enabled || em.keyCode != key)
                        continue;
                    string name = ReInput.mapping.GetAction(em.actionId)?.name ?? ("#" + em.actionId);
                    if (!string.IsNullOrEmpty(cat))
                        name += " [" + cat + "]";
                    if (em.modifierKeyFlags != ModifierKeyFlags.None)
                        name += " (" + em.modifierKeyFlags + ")";
                    if (!conflicts.Contains(name))
                        conflicts.Add(name);
                }
            }
        }

        // ExtraHotkeysReborn saves binds in Mods/ExtraHotkeysReborn.json (assembly name + .json)
        private static bool TryExtraHotkeysDrink(out KeyCode key)
        {
            key = KeyCode.None;
            try
            {
                string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Mods", "ExtraHotkeysReborn.json"));
                if (!File.Exists(path))
                    return false;
                var match = Regex.Match(File.ReadAllText(path), "\"Drink\"\\s*:\\s*\"?([A-Za-z][A-Za-z0-9]*)\"?");
                if (!match.Success)
                    return false;
                return Enum.TryParse(match.Groups[1].Value, out key) && key != KeyCode.None;
            }
            catch (Exception ex)
            {
                HydrateMod.Debug("could not read ExtraHotkeysReborn drink bind: " + ex.Message);
                return false;
            }
        }
    }
}
