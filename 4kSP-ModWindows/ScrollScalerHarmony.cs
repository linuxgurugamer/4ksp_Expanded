using HarmonyLib;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _4kSP_ModWindows
{
    // Scales mouse-wheel scrolling for all Unity uGUI ScrollRects (VAB/SPH
    // parts list, R&D parts list, PAW, Contracts, Craft dialog, Settings,
    // etc.). Scaling PointerEventData.scrollDelta in a Prefix and restoring
    // it in a Postfix avoids mutating ScrollRect state and prevents nested
    // handlers from double-multiplying.
    [HarmonyPatch(typeof(ScrollRect), "OnScroll", new Type[] { typeof(PointerEventData) })]
    public static class Patch_uGUI_ScrollRect_OnScroll
    {
        internal struct State
        {
            public bool Applied;
            public Vector2 SavedDelta;
        }

        static void Prefix(PointerEventData data, ref State __state)
        {
            __state.Applied = false;
            try
            {
                if (data == null)
                    return;

                float mult = _4kSP_RnD.ScrollScalerConfig.EffectiveUGuiMultiplier;
                if (Mathf.Abs(mult - 1f) < 0.005f)
                    return;

                __state.SavedDelta = data.scrollDelta;
                __state.Applied = true;
                data.scrollDelta = __state.SavedDelta * mult;
            }
            catch (Exception e)
            {
                if (__state.Applied && data != null)
                {
                    data.scrollDelta = __state.SavedDelta;
                    __state.Applied = false;
                }
                Debug.LogError("[4kSP-Scroll] uGUI Prefix err: " + e);
            }
        }

        static void Postfix(PointerEventData data, ref State __state)
        {
            if (__state.Applied && data != null)
                data.scrollDelta = __state.SavedDelta;
        }
    }

    // Scales mouse-wheel scrolling for all Unity IMGUI scroll views
    // (GUI.BeginScrollView / GUILayout.BeginScrollView). Both families
    // funnel mouse-wheel handling through GUI.EndScrollView(bool), which
    // reads Event.current.delta when Event.current.type == ScrollWheel.
    // Restoring Event.current.delta in the Postfix guarantees nested scroll
    // views never compound the multiplier.
    [HarmonyPatch(typeof(GUI), "EndScrollView", new Type[] { typeof(bool) })]
    public static class Patch_IMGUI_EndScrollView
    {
        internal struct State
        {
            public bool Applied;
            public Vector2 SavedDelta;
        }

        static void Prefix(bool handleScrollWheel, ref State __state)
        {
            __state.Applied = false;
            try
            {
                if (!handleScrollWheel)
                    return;

                Event e = Event.current;
                if (e == null || e.type != EventType.ScrollWheel)
                    return;

                float mult = _4kSP_RnD.ScrollScalerConfig.EffectiveIMGuiMultiplier;
                if (Mathf.Abs(mult - 1f) < 0.005f)
                    return;

                __state.SavedDelta = e.delta;
                __state.Applied = true;
                e.delta = __state.SavedDelta * mult;
            }
            catch (Exception e)
            {
                if (__state.Applied && Event.current != null)
                {
                    Event.current.delta = __state.SavedDelta;
                    __state.Applied = false;
                }
                Debug.LogError("[4kSP-Scroll] IMGUI Prefix err: " + e);
            }
        }

        static void Postfix(ref State __state)
        {
            if (__state.Applied && Event.current != null)
                Event.current.delta = __state.SavedDelta;
        }
    }
}
