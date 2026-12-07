using BepInEx;
using HarmonyLib;

namespace LiveSkillsMenu;

[BepInPlugin("zortnag.LiveSkillsMenu", "Live Skills Menu", BuildInfo.Version)]
public sealed class Plugin : BaseUnityPlugin
{
    private readonly Harmony _harmony = new("zortnag.LiveSkillsMenu");

    private void Awake()
    {
        _harmony.PatchAll(typeof(Plugin).Assembly);
    }

    private void OnDestroy()
    {
        _harmony.UnpatchSelf();
    }
}
