using System.Collections;
using HarmonyLib;

namespace LiveSkillsMenu;

[HarmonyPatch(typeof(SkillsDialog), "SelectFirstEntry")]
internal static class DialogSelectFirstEntryPatch
{
    private static bool Prefix(SkillsDialog __instance, ref IEnumerator __result)
    {
        if (DialogState.ByDialog.TryGetValue(__instance, out var dialogState) && dialogState.IsRebuilding)
        {
            __result = EmptySelection();
            return false;
        }
        return true;
    }

    private static IEnumerator EmptySelection()
    {
        yield break;
    }
}
