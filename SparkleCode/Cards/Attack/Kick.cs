using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Attack;

public class Kick() : SparkleCard(0, CardType.Attack,
    CardRarity.Basic, TargetType.AnyEnemy), IMaskTarget
{
    // Index: ST-01
    
    private const decimal BASE_VAL = 3m;
    private const decimal UPG_VAL = 1m;

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike, SparkleCardTags.BaseDeck];


    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(BASE_VAL, ValueProp.Move), new LaughVar()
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
        DynamicVars.Damage.UpgradeValueBy(UPG_VAL);
    }
    
    public static IEnumerable<Kick> Create(Player owner, int amount, ICombatState combatState)
    {
        List<Kick> kickList = new List<Kick>();
        for (int index = 0; index < amount; ++index)
            kickList.Add(combatState.CreateCard<Kick>(owner));
        return kickList;
    }
    
}