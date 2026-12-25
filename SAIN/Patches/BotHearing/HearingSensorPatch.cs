using System.Reflection;
using HarmonyLib;

namespace SAIN.Patches.BotHearing;

/// <summary>
/// This patch is used to disable BSG's bot hearing for a bot when using SAIN
/// </summary>
public class HearingSensorPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
#if SPT5_IL2CPP
        return AccessTools.Method(typeof(BotHearingSensor), nameof(BotHearingSensor.OnSoundPlayed));
#else
        return AccessTools.Method(typeof(BotHearingSensor), nameof(BotHearingSensor.Init));
#endif
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotHearingSensor __instance)
    {
        return SAINEnableClass.IsSAINDisabledForBot(__instance._botOwner);
    }
}
