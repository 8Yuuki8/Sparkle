using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sparkle.SparkleCode.Cards.Attack;

public class HypeFarming() : SparkleCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy)
{
    // Index: C-09
    
    private const decimal BASE_VAL = 4m;
    private const decimal EXT_VAL = 2m;
    private const decimal UPG_VAL = 2m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CalculationBaseVar(BASE_VAL),
        new ExtraDamageVar(EXT_VAL),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(((card, _) 
            => CombatManager.Instance.History.CardPlaysFinished.Count<CardPlayFinishedEntry>(e => e.HappenedThisTurn(card.CombatState) && e.CardPlay.Player == card.Owner)))
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);

    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationBase.UpgradeValueBy(UPG_VAL);
    }
}