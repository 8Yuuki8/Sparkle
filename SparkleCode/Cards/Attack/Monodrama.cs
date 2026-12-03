using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sparkle.SparkleCode.Cards.Attack;

public class Monodrama() : SparkleCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy)
{
    // Index: C-01
    
    private const decimal BASE_VAL = 7m;
    private const decimal UPG_VAL = 2m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(BASE_VAL, ValueProp.Move)
    ]
    
    ;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(CombatState!.CreateCard<Kick>(Owner), PileType.Discard, Owner));
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(UPG_VAL);
    }
}