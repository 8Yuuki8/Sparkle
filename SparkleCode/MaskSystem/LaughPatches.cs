using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sparkle.SparkleCode.MaskSystem;

/// <summary>
/// Design rule (section 6.1): Laugh is a FIXED number. It is not multiplied by Weak / Vulnerable / Frail and is not
/// boosted by Strength / Dexterity.
///
/// Damage is added after ordinary damage modifiers but before the game's cap pass, so Weak/Vulnerable affect the
/// card's base value while Laugh remains fixed and damage caps still apply. Block is added after its modifiers.
/// </summary>
public static class LaughPatches
{
    private static readonly AsyncLocal<HashSet<CardModel>?> SuppressedCardSources = new();

    /// <summary>
    /// Pop attacks already use Laugh as their base damage. Suppress the Masked-card bonus for the same source
    /// while those attacks resolve so a Pop on a Masked Kick does not add Laugh twice.
    /// </summary>
    public static IDisposable SuppressLaughFor(CardModel cardSource)
    {
        var previous = SuppressedCardSources.Value;
        var current = previous == null ? new HashSet<CardModel>() : new HashSet<CardModel>(previous);
        current.Add(cardSource);
        SuppressedCardSources.Value = current;
        return new LaughSuppressionScope(previous);
    }

    private static bool IsSuppressed(CardModel? cardSource)
        => cardSource != null && SuppressedCardSources.Value?.Contains(cardSource) == true;

    private sealed class LaughSuppressionScope(HashSet<CardModel>? previous) : IDisposable
    {
        public void Dispose() => SuppressedCardSources.Value = previous;
    }

    // Only "powered" card attacks/blocks: the same ones Strength and Weak would normally touch.
    private static bool IsPoweredMove(ValueProp props)
        => props.HasFlag(ValueProp.Move) && !props.HasFlag(ValueProp.Unpowered);

    [HarmonyPatch]
    private static class DamagePatch
    {
        private static MethodInfo TargetMethod()
        {
            return AccessTools.Method(typeof(Hook), "ModifyDamageInternal")
                   ?? throw new MissingMethodException(typeof(Hook).FullName, "ModifyDamageInternal");
        }

        [HarmonyTranspiler]
        private static IEnumerable<CodeInstruction> AddLaughBeforeDamageCaps(
            IEnumerable<CodeInstruction> instructions,
            MethodBase original)
        {
            var code = instructions.ToList();
            var capMethod = AccessTools.Method(typeof(AbstractModel), nameof(AbstractModel.ModifyDamageCap))
                            ?? throw new MissingMethodException(typeof(AbstractModel).FullName,
                                nameof(AbstractModel.ModifyDamageCap));

            var capCallIndex = code.FindIndex(instruction => instruction.Calls(capMethod));
            if (capCallIndex < 0)
                throw new InvalidOperationException("Could not find the damage-cap pass in Hook.ModifyDamageInternal.");

            var listenerLoopIndex = -1;
            for (var index = capCallIndex - 1; index >= 0; index--)
            {
                if (code[index].operand is MethodInfo { Name: "IterateHookListeners" })
                {
                    listenerLoopIndex = index;
                    break;
                }
            }

            if (listenerLoopIndex < 0)
                throw new InvalidOperationException(
                    "Could not locate the damage-cap listener loop in Hook.ModifyDamageInternal.");

            var damageLocal = original.GetMethodBody()?.LocalVariables
                .FirstOrDefault(local => local.LocalType == typeof(decimal))?.LocalIndex;
            if (damageLocal == null)
                throw new InvalidOperationException(
                    "Could not locate the modified damage local in Hook.ModifyDamageInternal.");

            var parameters = original.GetParameters();
            var propsArgument = Array.FindIndex(parameters,
                parameter => parameter.ParameterType == typeof(ValueProp));
            var cardSourceArgument = Array.FindIndex(parameters,
                parameter => parameter.ParameterType == typeof(CardModel));
            if (propsArgument < 0 || cardSourceArgument < 0)
                throw new InvalidOperationException(
                    "Could not locate ValueProp and CardModel arguments in Hook.ModifyDamageInternal.");

            code.InsertRange(listenerLoopIndex,
            [
                CodeInstruction.LoadLocal(damageLocal.Value),
                CodeInstruction.LoadArgument(propsArgument),
                CodeInstruction.LoadArgument(cardSourceArgument),
                CodeInstruction.Call(typeof(LaughPatches), nameof(AddLaughBeforeCaps)),
                CodeInstruction.StoreLocal(damageLocal.Value)
            ]);

            return code;
        }
    }

    private static decimal AddLaughBeforeCaps(decimal damage, ValueProp props, CardModel? cardSource)
    {
        if (cardSource == null || IsSuppressed(cardSource) || !IsPoweredMove(props)) return damage;

        return damage + MaskSingleton.LaughBonusFor(cardSource);
    }

    [HarmonyPatch(typeof(Hook), nameof(Hook.ModifyBlock))]
    private static class BlockPatch
    {
        [HarmonyPostfix]
        private static void AddLaugh(ref decimal __result, ValueProp props, CardModel? cardSource)
        {
            if (cardSource == null || IsSuppressed(cardSource) || !IsPoweredMove(props)) return;

            var laugh = MaskSingleton.LaughBonusFor(cardSource);
            if (laugh > 0) __result += laugh;
        }
    }
}
