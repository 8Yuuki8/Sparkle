using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Sparkle.SparkleCode.Cards;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Skill;

public class Defend() : SparkleCard(0, CardType.Skill,
    CardRarity.Basic, TargetType.Self), IMaskTarget
{
    // Index: ST-02
    
    private const decimal BASE_VAL = 3m;
    private const decimal UPG_VAL = 1m;

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend, SparkleCardTags.BaseDeck];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(BASE_VAL, ValueProp.Move), new LaughVar()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, DynamicVars.Block, play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(UPG_VAL);
    }
    
    public static IEnumerable<Defend> Create(Player owner, int amount, ICombatState combatState)
    {
        List<Defend> defendList = new List<Defend>();
        for (int index = 0; index < amount; ++index)
            defendList.Add(combatState.CreateCard<Defend>(owner));
        return defendList;
    }
    
}