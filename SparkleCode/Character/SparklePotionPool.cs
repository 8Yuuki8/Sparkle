using BaseLib.Abstracts;
using Godot;
using Sparkle.SparkleCode.Extensions;

namespace Sparkle.SparkleCode.Character;

public class SparklePotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Sparkle.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}