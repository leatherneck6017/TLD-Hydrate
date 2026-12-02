using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace Hydrate
{
    // IMGUI on top of FrozTLDMod (that HUD uses GUI.depth = -1000; lower depth draws in front)
    internal static class RemainingLabel
    {
        private const float TopMargin = 16f;
        private static GUIStyle s_style;
        private static Font s_font;
        private static int s_baseFontSize;
        private static bool s_loggedFont;
        private static bool s_loggedShow;

        internal static void OnGUI()
        {
            if (!Patches.TryGetDisplay(out string text, out float alpha))
            {
                s_loggedShow = false;
                return;
            }

            GUI.depth = -2000;
            var style = Style();
            var source = BannerSource();
            EnsureFont(style, source);
            style.fontSize = PixelFontSize(source);

            float scale = Scale(source);
            float top = TopMargin * scale;
            var content = new GUIContent(text);
            float height = style.CalcHeight(content, Screen.width);
            var rect = new Rect(0f, top, Screen.width, height + 4f);
            var shadow = new Rect(rect.x + 1f, rect.y + 1f, rect.width, rect.height);

            var oldColor = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, alpha * 0.85f);
            GUI.Label(shadow, content, style);
            // same yellow as Fire Forecast
            GUI.color = new Color(1f, 0.82f, 0.4f, alpha);
            GUI.Label(rect, content, style);
            GUI.color = oldColor;

            if (!s_loggedShow)
            {
                s_loggedShow = true;
                HydrateMod.Debug(
                    "imgui shown alpha=" + alpha.ToString("0.###") +
                    " depth=" + GUI.depth +
                    " font=" + FontName(style) +
                    " fontSize=" + style.fontSize +
                    " pos=top-center");
            }
        }

        private static GUIStyle Style()
        {
            if (s_style != null)
                return s_style;
            s_style = new GUIStyle(GUI.skin.label);
            s_style.alignment = TextAnchor.UpperCenter;
            s_style.fontStyle = FontStyle.Normal;
            s_style.wordWrap = true;
            s_style.richText = false;
            return s_style;
        }

        // DRANK banner / Fire Forecast both use a HUD UILabel; grab its Unity Font for IMGUI
        private static void EnsureFont(GUIStyle style, UILabel source)
        {
            if (s_font != null)
            {
                style.font = s_font;
                return;
            }

            var font = FontFrom(source);
            if (font != null)
            {
                s_font = font;
                s_baseFontSize = source.fontSize > 0 ? source.fontSize : source.defaultFontSize;
                style.font = font;
                if (!s_loggedFont)
                {
                    s_loggedFont = true;
                    HydrateMod.Debug("imgui font=" + font.name + " baseSize=" + s_baseFontSize);
                }
                return;
            }

            if (!s_loggedFont && source != null)
            {
                s_loggedFont = true;
                HydrateMod.Debug("imgui font=default (gear-message font not found)");
            }
        }

        private static Font FontFrom(UILabel label)
        {
            if (label == null)
                return null;
            if (label.trueTypeFont != null)
                return label.trueTypeFont;
            if (label.bitmapFont != null && label.bitmapFont.dynamicFont != null)
                return label.bitmapFont.dynamicFont;
            var amb = label.ambigiousFont;
            if (amb != null)
            {
                var ttf = amb.TryCast<Font>();
                if (ttf != null)
                    return ttf;
                var ui = amb.TryCast<UIFont>();
                if (ui != null && ui.dynamicFont != null)
                    return ui.dynamicFont;
            }
            return null;
        }

        // NGUI sizes are in UIRoot virtual pixels; screen pixels = size * Screen.height / activeHeight
        private static int PixelFontSize(UILabel source)
        {
            int baseSize = s_baseFontSize > 0 ? s_baseFontSize : 22;
            float scale = Scale(source);
            if (source != null)
                scale *= source.transform.localScale.y;
            return Mathf.Max(12, Mathf.RoundToInt(baseSize * scale));
        }

        private static float Scale(UILabel source)
        {
            var root = Root(source);
            if (root != null && root.activeHeight > 0)
                return (float)Screen.height / root.activeHeight;
            float scale = Screen.height / 1080f;
            return scale < 0.5f ? 0.5f : scale;
        }

        private static UIRoot Root(UILabel source)
        {
            if (source == null)
                return null;
            var go = NGUITools.GetRoot(source.gameObject);
            if (go != null)
                return go.GetComponent<UIRoot>();
            return source.GetComponentInParent<UIRoot>();
        }

        private static UILabel BannerSource()
        {
            var hud = InterfaceManager.GetPanel<Panel_HUD>();
            if (hud == null)
                return null;
            if (hud.m_Label_GearMessageHeader != null)
                return hud.m_Label_GearMessageHeader;
            return hud.m_Label_GearMessageText;
        }

        private static string FontName(GUIStyle style)
        {
            if (style != null && style.font != null)
                return style.font.name;
            return "default";
        }
    }
}
