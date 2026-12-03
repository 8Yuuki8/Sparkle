using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.KeywordLogic;

[HarmonyPatch(typeof(WeakPower), nameof(WeakPower.ModifyDamageMultiplicative))]
internal static class TrickWeakDamagePatch
{
    [ThreadStatic]
    private static bool _calculatingVanillaMultiplier;

    [HarmonyPostfix]
    private static void ApplyTrickWeakBonus(
        WeakPower __instance,
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay,
        ref decimal __result)
    {
        if (_calculatingVanillaMultiplier
            || !TrickDamagePatch.IsPoweredTrick(cardSource, props)
            || amount <= 0)
        {
            return;
        }

        var attackerWeak = dealer?.GetPower<WeakPower>();
        var targetWeak = target?.GetPower<WeakPower>();
        var anchorWeak = attackerWeak ?? targetWeak;
        if (anchorWeak == null)
            return;

        if (__instance != anchorWeak)
        {
            __result = 1m;
            return;
        }

        var bonus = attackerWeak == null ? 0m : 1m - __result;
        if (targetWeak != null && targetWeak != attackerWeak)
        {
            var targetWeakMultiplier = GetWeakMultiplier(
                targetWeak, target, amount, props, targetWeak.Owner, cardSource, cardPlay);
            bonus += 1m - targetWeakMultiplier;
        }

        // Hook combines multiplicative modifiers by multiplying them. Return the
        // combined Trick factor from one WeakPower so the two Weak contributions
        // add, as the keyword description specifies.
        __result = Math.Max(0m, 1m + bonus);
    }

    private static decimal GetWeakMultiplier(
        WeakPower weak,
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        _calculatingVanillaMultiplier = true;
        try
        {
            return weak.ModifyDamageMultiplicative(
                target, amount, props, dealer, cardSource, cardPlay);
        }
        finally
        {
            _calculatingVanillaMultiplier = false;
        }
    }
}

[HarmonyPatch(typeof(VulnerablePower), nameof(VulnerablePower.ModifyDamageMultiplicative))]
internal static class TrickVulnerableDamagePatch
{
    [HarmonyPrefix]
    private static bool IgnoreVulnerable(
        CardModel? cardSource,
        ValueProp props,
        ref decimal __result)
    {
        if (!TrickDamagePatch.IsPoweredTrick(cardSource, props))
            return true;

        __result = 1m;
        return false;
    }
}

internal static class TrickDamagePatch
{
    public static bool IsPoweredTrick(CardModel? card, ValueProp props)
        => card?.Keywords.Contains(SparkleKeywords.Trick) == true
           && props.HasFlag(ValueProp.Move)
           && !props.HasFlag(ValueProp.Unpowered);
}
