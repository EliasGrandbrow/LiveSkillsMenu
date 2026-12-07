using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace LiveSkillsMenu;

[HarmonyPatch(typeof(SkillsDialog), nameof(SkillsDialog.Setup))]
internal static class DialogSetupPatch
{
    private static void Postfix(SkillsDialog __instance, Player __0, List<GameObject> ___m_elements)
    {
        DialogState.ByDialog.Remove(__instance);
        if (__0 == Player.m_localPlayer && __0)
        {
            DialogState.ByDialog.Add(__instance, new DialogState(__0, ___m_elements));
        }
    }
}
