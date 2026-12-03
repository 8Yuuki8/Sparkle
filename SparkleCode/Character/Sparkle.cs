using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using Sparkle.SparkleCode.Cards.Attack;
using Sparkle.SparkleCode.Cards.Role;
using Sparkle.SparkleCode.Cards.Skill;
using Sparkle.SparkleCode.Extensions;
using Sparkle.SparkleCode.Relics;

namespace Sparkle.SparkleCode.Character;

public class Sparkle : PlaceholderCharacterModel
{
    public const string CharacterId = "Sparkle";
    
    public static readonly Color Color = new("#FF3B6F");
    public override Color MapDrawingColor => new("#FF3B6F");
    public override Color RemoteTargetingLineColor => new("#FF9EC5");
    public override Color RemoteTargetingLineOutline => Colors.Black;

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Feminine;
    public override int StartingHp => 70;
    public override int MaxEnergy => 2;

    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<Kick>(),
        ModelDb.Card<Kick>(),
        ModelDb.Card<Kick>(),
        ModelDb.Card<Kick>(),
        ModelDb.Card<Kick>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<Defend>(),
        ModelDb.Card<FoolsMask>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<Everveil>()
    ];
    
    public override CardPoolModel CardPool => ModelDb.CardPool<SparkleCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<SparkleRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<SparklePotionPool>();
    
    /*  PlaceholderCharacterModel will use placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets. 
        These are just some of the simplest assets, given some placeholders to differentiate your character with. 
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    public override string CustomIconTexturePath => "character_icon_sparkle.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_sparkle.png".CharacterUiPath();
}