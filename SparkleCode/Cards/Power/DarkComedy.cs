using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.MaskSystem;
using Sparkle.SparkleCode.Powers;

namespace Sparkle.SparkleCode.Cards.Power;

public class DarkComedy() : SparkleCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    // Index: U-33

    protected override IEnumerable<DynamicVar> CanonicalVars => [new LaughAddVar(1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // The power's Amount is the Laugh gained per attack, so a second copy gives +2 per attack.
        await PowerCmd.Apply<DarkComedyPower>(
            choiceContext, Owner.Creature, DynamicVars.LaughAdd.BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
        AddKeyword(CardKeyword.Innate);
    }
}
