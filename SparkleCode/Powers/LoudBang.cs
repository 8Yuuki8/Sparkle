using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using Sparkle.SparkleCode.KeywordLogic;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.Powers;

/// <summary>
/// Loud Bang (U-36): Pop deals Amount additional damage.
/// The power is only a marker. PopLogic.Resolve adds up every <see cref="IPopDamageModifier"/> on the owner and puts
/// the total into each hit's base damage, so a card's own Pop, Hanabi's Pop and an extra Pop all get it.
/// Playing Loud Bang again stacks (2 + 2 = 4), like Accuracy.
/// </summary>
public sealed class LoudBangPower : SparklePower, IPopDamageModifier
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public int PopDamageBonus => Amount;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromKeyword(SparkleKeywords.Pop)];
}