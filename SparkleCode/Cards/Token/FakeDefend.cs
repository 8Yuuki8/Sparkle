using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace Sparkle.SparkleCode.Cards.Token;

[Pool(typeof(TokenCardPool))]
public class FakeDefend() : SparkleCard(0, CardType.Skill,
    CardRarity.Token, TargetType.Self)
{
    // Index: NOT_INDEXED
    
    private const decimal BASE_VAL = 5m;
    private const decimal UPG_VAL = 2m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(BASE_VAL, ValueProp.Move)];

    public override HashSet<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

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
}