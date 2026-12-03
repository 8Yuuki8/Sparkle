using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Sparkle.SparkleCode.Character;
using Sparkle.SparkleCode.Extensions;

namespace Sparkle.SparkleCode.Potions;

[Pool(typeof(SparklePotionPool))]
public abstract class SparklePotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}