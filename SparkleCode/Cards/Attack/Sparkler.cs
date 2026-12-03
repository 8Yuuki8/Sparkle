using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Cards.Attack;

public class Sparkler() : SparkleCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.RandomEnemy)
{
    // Index: U-06
    
    private const decimal BASE_VAL = 2m;
    private const int ENERGY_VAL = 2;
    private const decimal UPG_VAL = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PopCountVar(BASE_VAL),
        new EnergyVar(ENERGY_VAL)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PopLogic.Resolve(choiceContext, play, DynamicVars.PopCount.IntValue);
        if (WasCardExhaustedThisTurn)
        {
            await PlayerCmd.GainEnergy(DynamicVars.Energy.BaseValue, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.PopCount.UpgradeValueBy(UPG_VAL);
    }
    
    private bool WasCardExhaustedThisTurn
    {
        get
        {
            return CombatManager.Instance.History.Entries.OfType<CardExhaustedEntry>().
                Any(e => e.HappenedThisTurn(CombatState) && e.Actor == Owner.Creature);
        }
    }
}