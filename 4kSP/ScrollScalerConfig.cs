using System;
using System.IO;
using FourkSP;
using UnityEngine;

namespace _4kSP_RnD
{
    // Persists UI scroll-speed multiplier settings to
    // GameData/4kSP/PluginData/ScrollScaler.cfg using KSP's native
    // ConfigNode format. Follows the same Load()/Save() pattern as
    // RDScalerConfig and ModWindowScalerConfig.
    //
    // On high-DPI monitors (and especially under Linux/Xwayland), Unity's
    // uGUI ScrollRects and IMGUI ScrollViews scroll only a few pixels per
    // mouse-wheel notch. Defaults to 1.0x so existing setups see no change
    // until configured.
    public static class ScrollScalerConfig
    {
        public const float DefaultMultiplier = 1.0f;
        public const float MinMultiplier = 0.25f;
        public const float MaxMultiplier = 15.0f;

        public static bool Enabled = true;
        public static bool UseStockUIScale = false;
        public static float ScrollMultiplier = DefaultMultiplier;
        public static bool ScaleStockUI = true;
        public static bool ScaleModWindows = true;

        public static bool EffectiveEnabled
        {
            get
            {
                if (!Enabled) return false;
                Game game = HighLogic.CurrentGame;
                if (game == null) return true;
                return game.Parameters.CustomParams<_4kSP>().scrollScalerEnabled;
            }
        }

        public static float CurrentMultiplier()
        {
            float m = UseStockUIScale ? GameSettings.UI_SCALE : ScrollMultiplier;
            return Mathf.Clamp(m, MinMultiplier, MaxMultiplier);
        }

        public static float EffectiveUGuiMultiplier
        {
            get
            {
                return (EffectiveEnabled && ScaleStockUI) ? CurrentMultiplier() : 1f;
            }
        }

        public static float EffectiveIMGuiMultiplier
        {
            get
            {
                return (EffectiveEnabled && ScaleModWindows) ? CurrentMultiplier() : 1f;
            }
        }

        private static string ConfigPath
        {
            get
            {
                return Path.Combine(
                    KSPUtil.ApplicationRootPath,
                    "GameData/4kSP/PluginData/ScrollScaler.cfg");
            }
        }

        private const string TAG = "[4kSP-Scroll/Cfg]";
        private const string ROOT = "SCROLLSCALER";

        public static void Load()
        {
            try
            {
                string path = ConfigPath;

                if (!File.Exists(path))
                {
                    Save();
                    return;
                }

                ConfigNode root = ConfigNode.Load(path);
                ConfigNode node = root != null ? root.GetNode(ROOT) : null;
                if (node == null)
                {
                    Save();
                    return;
                }

                bool b = false;
                if (node.TryGetValue("enabled", ref b)) Enabled = b;
                if (node.TryGetValue("useStockUIScale", ref b)) UseStockUIScale = b;
                if (node.TryGetValue("scaleStockUI", ref b)) ScaleStockUI = b;
                if (node.TryGetValue("scaleModWindows", ref b)) ScaleModWindows = b;

                float f = 0f;
                if (node.TryGetValue("scrollMultiplier", ref f))
                    ScrollMultiplier = Mathf.Clamp(f, MinMultiplier, MaxMultiplier);
            }
            catch (Exception e)
            {
                Debug.LogError(TAG + " Load err: " + e);
            }
        }

        public static void Save()
        {
            try
            {
                string path = ConfigPath;
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                ConfigNode root = new ConfigNode();
                ConfigNode node = root.AddNode(ROOT);

                node.AddValue("enabled", Enabled);
                node.AddValue("useStockUIScale", UseStockUIScale);
                node.AddValue("scrollMultiplier", ScrollMultiplier);
                node.AddValue("scaleStockUI", ScaleStockUI);
                node.AddValue("scaleModWindows", ScaleModWindows);

                root.Save(path);
            }
            catch (Exception e)
            {
                Debug.LogError(TAG + " Save err: " + e);
            }
        }

        public static void ResetDefaults()
        {
            Enabled = true;
            UseStockUIScale = false;
            ScrollMultiplier = DefaultMultiplier;
            ScaleStockUI = true;
            ScaleModWindows = true;
        }
    }
}
