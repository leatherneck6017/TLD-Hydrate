using System;
using HarmonyLib;
using Il2Cpp;
using UnityEngine;

namespace Hydrate
{
    internal static class Patches
    {
        private const float FadeIn = 0.25f;
        private const float Hold = 2.5f;
        private const float FadeOut = 0.75f;
        private const float Duration = FadeIn + Hold + FadeOut;

        private static bool s_showing;
        private static string s_text;
        private static float s_startedAt;

        // water from inventory, the radial, a bottle, or a pot all end up here after the progress bar
        [HarmonyPatch(typeof(PlayerManager), nameof(PlayerManager.OnDrinkWaterComplete))]
        private static class DrinkCompletePatch
        {
            private static void Postfix(bool success, bool playerCancel, float progress)
            {
                HydrateMod.Debug(
                    "drink complete success=" + success +
                    " cancel=" + playerCancel +
                    " progress=" + progress.ToString("0.###"));
                if (!HydrateMod.Enabled)
                    return;
                Arm("OnDrinkWaterComplete");
            }
        }

        // all GearMessage.AddMessage overloads funnel here, including a queued DRANK banner
        [HarmonyPatch(typeof(GearMessage), "AddMessageToQueue")]
        private static class AddMessageToQueuePatch
        {
            private static void Postfix(GearMessage.GearMessageInfo newGearMessage)
            {
                if (!HydrateMod.Enabled || newGearMessage == null)
                    return;
                if (!IsDrinkHeader(newGearMessage.m_HeaderText))
                    return;
                HydrateMod.Debug("DRANK gear-message queued");
                Arm("AddMessageToQueue");
            }
        }

        internal static void Tick()
        {
            if (!s_showing)
                return;
            // don't treat fade-in alpha 0 as finished — that hid the line immediately on arm
            if (Time.unscaledTime - s_startedAt >= Duration)
                Finish("display finished");
        }

        internal static bool TryGetDisplay(out string text, out float alpha)
        {
            text = null;
            alpha = 0f;
            if (!s_showing || string.IsNullOrEmpty(s_text))
                return false;
            float t = Time.unscaledTime - s_startedAt;
            if (t >= Duration)
                return false;
            text = s_text;
            alpha = AlphaAt(t);
            return true;
        }

        internal static void Finish(string reason)
        {
            HydrateMod.Debug("hiding label (" + reason + ")");
            s_showing = false;
            s_text = null;
        }

        private static void Arm(string source)
        {
            try
            {
                s_text = HydrateMod.RemainingText();
            }
            catch (Exception ex)
            {
                HydrateMod.Debug("failed to read remaining water after " + source + ": " + ex);
                return;
            }

            s_showing = true;
            s_startedAt = Time.unscaledTime;
            HydrateMod.Debug("drink detected via " + source + ", remaining '" + s_text + "'");
        }

        private static float AlphaAt(float t)
        {
            if (t <= 0f)
                return 0f;
            if (t < FadeIn)
                return t / FadeIn;
            if (t < FadeIn + Hold)
                return 1f;
            if (t < Duration)
                return 1f - (t - FadeIn - Hold) / FadeOut;
            return 0f;
        }

        private static bool IsDrinkHeader(string header)
        {
            if (string.IsNullOrEmpty(header))
                return false;
            string expected = Localization.Get("GAMEPLAY_Drank");
            if (string.IsNullOrEmpty(expected))
                return false;
            return string.Equals(header.Trim(), expected.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
