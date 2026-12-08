using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace LiveSkillsMenu;

[HarmonyPatch(typeof(SkillsDialog), "Update")]
internal static class DialogUpdatePatch
{
    private static void Postfix(SkillsDialog __instance, List<GameObject> ___m_elements, ref int ___m_selectionIndex)
    {
        if (DialogState.ByDialog.TryGetValue(__instance, out var dialogState))
        {
            ___m_selectionIndex = dialogState.Refresh(__instance, ___m_elements, ___m_selectionIndex);
        }
    }
}
