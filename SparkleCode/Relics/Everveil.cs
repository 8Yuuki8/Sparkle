using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;
using Sparkle.SparkleCode.MaskSystem;
using Sparkle.SparkleCode.Potions;

namespace Sparkle.SparkleCode.Relics;

public class Everveil : SparkleRelic
{
    private int _combatRewardsSeen;

    public override RelicRarity Rarity => RelicRarity.Starter;
    public override bool HasUponPickupEffect => true;

    /// <summary>Act 1 combats that offered rewards so far. Saved with the run to keep the potion cadence.</summary>
    [SavedProperty]
    public int CombatRewardsSeen
    {
        get => _combatRewardsSeen;
        set
        {
            AssertMutable();
            _combatRewardsSeen = value;
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            var act = IsMutable && Owner.RunState.CurrentActIndex != 0 ? "act_2" : "act_1";
            yield return new HoverTip(
                new LocString("relics", $"{Id.Entry}.{act}_title"),
                new LocString("relics", $"{Id.Entry}.{act}_toolkit"),
                Icon);
        }
    }

    public override async Task AfterObtained()
    {
        if (Owner.RunState.CurrentActIndex != 0)
            return;

        await PotionCmd.TryToProcure<SmokePotion>(Owner);
        await PotionCmd.TryToProcure<SparkPotion>(Owner);
    }

    public override Task AfterCardChangedPiles(CardModel card, PileType fromPile, AbstractModel? source)
    {
        if (card.Owner == Owner
            && card is IMaskTarget { InteractsWithMask: true }
            && fromPile == PileType.Play
            && card.Pile?.Type is PileType.Discard or PileType.Exhaust
            && !card.Keywords.Contains(CardKeyword.Exhaust))
        {
            CardCmd.ApplyKeyword(card, CardKeyword.Exhaust);
        }

        return Task.CompletedTask;
    }

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
    {
        if (player != Owner || room is not CombatRoom || Owner.RunState.CurrentActIndex != 0)
            return false;

        // 1st, 3rd, 5th... Act 1 combat gives a potion.
        var givesPotion = CombatRewardsSeen % 2 == 0;
        CombatRewardsSeen++;
        if (!givesPotion)
            return false;

        // PotionReward only accepts mutable potions.
        var potion = Owner.PlayerRng.Rewards.NextBool()
            ? ModelDb.Potion<SmokePotion>().ToMutable()
            : ModelDb.Potion<SparkPotion>().ToMutable();
        rewards.Add(new PotionReward(potion, player));
        Flash();

        return true;
    }

    public override decimal ModifyHandDraw(Player player, decimal draw)
    {
        if (player == Owner
            && Owner.RunState.CurrentActIndex >= 1
            && player.PlayerCombatState?.TurnNumber == 1)
        {
            return draw + 1m;
        }

        return draw;
    }
}