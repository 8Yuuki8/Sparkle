using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Powers;

public sealed class CrowdPleaserPower : CustomPowerModel, IHasSecondAmount
{
    private sealed class Data
    {
        public int ZeroCostPlays;
        public readonly HashSet<CardPlay> Pending = new(ReferenceEqualityComparer.Instance);
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    protected override object InitInternalData() => new Data();

    private Data State => GetInternalData<Data>();

    public string GetSecondAmount() => (GetInternalData<Data?>()?.ZeroCostPlays ?? 0).ToString();

    /// <summary>
    /// 0-cost as the card is played. Current Energy cost with every modifier, so Fool's Mask's Energy tax counts.
    /// </summary>
    internal static bool IsZeroCost(CardModel card)
        => !card.EnergyCost.CostsX && card.EnergyCost.GetWithModifiers(CostModifiers.All) <= 0;

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner)
            return Task.CompletedTask;

        State.ZeroCostPlays = 0;
        State.Pending.Clear();
        this.InvokeSecondAmountChanged();
        return Task.CompletedTask;
    }

    // The cost is read here, before the play resolves: by AfterCardPlayed a Masked stack may already be spent, which
    // would make a Masked Kick look free. The ping itself happens in AfterCardPlayed, after the card's own effect.
    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        var card = cardPlay.Card;
        if (cardPlay.IsFirstInSeries
            && card.Owner.Creature == Owner
            && !RoleCardPatches.IsRoleCard(card)
            && IsZeroCost(card))
        {
            State.Pending.Add(cardPlay);
        }

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (!State.Pending.Remove(cardPlay))
            return;

        State.ZeroCostPlays++;
        this.InvokeSecondAmountChanged();

        var target = CombatState.HittableEnemies.FirstOrDefault();
        if (target == null)
            return;
        
        var attack = DamageCmd.Attack(State.ZeroCostPlays)
            .FromCard(cardPlay.Card, cardPlay)
            .Targeting(target);
        await attack.WithValueProp(attack.DamageProps | ValueProp.Unpowered).Execute(choiceContext);
    }
}