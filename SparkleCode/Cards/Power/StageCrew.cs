using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.Powers;

namespace Sparkle.SparkleCode.Cards.Power;

[Pool(typeof(SparkleCardPool))]
public sealed class StageCrew() : SparkleCard(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    // Index: U-34

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StageCrewPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}