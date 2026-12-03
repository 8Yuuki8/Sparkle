using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sparkle.SparkleCode.Cards.Skill;
using Sparkle.SparkleCode.Cards.Token;

namespace Sparkle.SparkleCode.Potions;

public class SmokePotion : SparklePotion
{
    public override PotionRarity Rarity => PotionRarity.Token;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.Self;

    protected override Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
        => CardPileCmd.AddToCombatAndPreview<FakeDefend>(
            Owner.Creature, PileType.Hand, 2, Owner, CardPilePosition.Top);
}
