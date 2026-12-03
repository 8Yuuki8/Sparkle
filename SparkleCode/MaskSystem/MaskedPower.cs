using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Sparkle.SparkleCode.MaskSystem;

/// <summary>
/// The "Masked" status effect. Its Amount is the authoritative stack count.
/// Role logic decides what each stack does; this power owns adding, spending, and clearing the count.
/// </summary>
public sealed class MaskedPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int StackCount => Amount <= 0m
        ? 0
        : Amount >= int.MaxValue
            ? int.MaxValue
            : decimal.ToInt32(decimal.Truncate(Amount));

    public static Task AddStacks(
        PlayerChoiceContext choiceContext,
        Creature target,
        int amount,
        Creature? applier = null,
        CardModel? cardSource = null)
    {
        if (amount <= 0)
            return Task.CompletedTask;

        // Roles that do not use Masked (Sparxie, Voracity) cannot gain it: the gain simply does nothing.
        if (MaskSingleton.ActiveRole(target.Player) is { CanGainMasked: false })
            return Task.CompletedTask;

        return PowerCmd.Apply<MaskedPower>(
            choiceContext, target, amount, applier ?? target, cardSource);
    }

    /// <summary>Spend one stack. Returns true if that removed the final stack and power.</summary>
    public async Task<bool> SpendOne()
    {
        if (StackCount <= 0)
            return false;

        var wasLastStack = StackCount == 1;
        if (wasLastStack)
            await PowerCmd.Remove(this);
        else
            await PowerCmd.Decrement(this);

        return wasLastStack;
    }

    /// <summary>Remove one stack without assigning meaning to the remaining stacks.</summary>
    public async Task RemoveOne()
    {
        if (StackCount <= 0)
            return;

        if (StackCount == 1)
            await PowerCmd.Remove(this);
        else
            await PowerCmd.Decrement(this);
    }

    public Task ClearAll()
        => StackCount > 0 ? PowerCmd.Remove(this) : Task.CompletedTask;

    public override string? CustomPackedIconPath => "res://Sparkle/images/powers/masked_power_256.png";
    public override string? CustomBigIconPath => "res://Sparkle/images/powers/big/masked_power.png";
}