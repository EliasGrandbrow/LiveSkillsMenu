using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;

namespace LiveSkillsMenu;

[HarmonyPatch(typeof(SkillsDialog))]
internal static class DialogPatches
{
    private static readonly ConditionalWeakTable<SkillsDialog, DialogState> _dialogs = [];

    [HarmonyPostfix, HarmonyPatch("Setup")]
    private static void AfterSetup(SkillsDialog __instance, Player __0, List<GameObject> ___m_elements)
    {
        _dialogs.Remove(__instance);
        if (__0 == Player.m_localPlayer && __0)
        {
            _dialogs.Add(__instance, new DialogState(__0, ___m_elements));
        }
    }

    [HarmonyPostfix, HarmonyPatch("Update")]
    private static void AfterUpdate(
        SkillsDialog __instance,
        List<GameObject> ___m_elements,
        ref int ___m_selectionIndex,
        float ___m_baseListSize
    )
    {
        if (_dialogs.TryGetValue(__instance, out var dialogState))
        {
            dialogState.Refresh(__instance, ___m_elements, ref ___m_selectionIndex, ___m_baseListSize);
        }
    }
}
