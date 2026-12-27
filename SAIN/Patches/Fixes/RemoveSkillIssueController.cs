using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using EFT;
#if SPT5_IL2CPP
using EFT.Ballistics;
#endif
using HarmonyLib;

namespace SAIN.Patches.Fixes;

/// <summary>
/// This patch was added because BSG added a method that checks if people are headshot within a certain distance for certain bots
/// And if so, will stop that damage entirely.
/// </summary>
public class RemoveSkillIssueController : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
#if SPT5_IL2CPP
        return AccessTools.Method(typeof(BotEnemiesMissController), nameof(BotEnemiesMissController.ShouldApplyDamage));
#else
        return AccessTools.Method(typeof(BotOwner), nameof(BotOwner.ShouldApplyDamage));
#endif
    }

#if SPT5_IL2CPP
    [PatchPostfix]
    public static void AllowDamage(
        BotEnemiesMissController __instance,
        Player target,
        DamageInfo damage,
        EBodyPart bodyPartType,
        bool __runOriginal,
        ref bool __result
    )
    {
        if (
            !__runOriginal
            || __result
            || bodyPartType != EBodyPart.Head
            || target?.IsYourPlayer != true
            || damage.DamageType != EDamageType.Bullet
            || !(damage.Damage > 0f)
            || damage.BlockedBy.HasValue
            || damage.DeflectedBy.HasValue
            || damage.DidArmorDamage > 0f
        )
        {
            return;
        }

        var owner = __instance._owner;
        if (
            owner == null
            || owner.BotState != EBotState.Active
            || owner.IsDead
            || owner.EnemiesController?.MissController?.Pointer != __instance.Pointer
            || damage.Player?.iPlayer is not { IsAI: true } shooter
            || shooter.AIData?.BotOwner?.Pointer != owner.Pointer
            || owner.GetPlayer?.RaidId != shooter.RaidId
            || !SAINEnableClass.GetSAIN(owner.ProfileId, out var bot)
            || bot?.BotOwner?.Pointer != owner.Pointer
            || SAINEnableClass.IsBotExcluded(owner)
        )
        {
            return;
        }
        __result = true;
    }
#else
    [PatchTranspiler]
    public static IEnumerable<CodeInstruction> Transpile()
    {
        return [new CodeInstruction(OpCodes.Ldc_I4_1), new CodeInstruction(OpCodes.Ret)];
    }
#endif
}
