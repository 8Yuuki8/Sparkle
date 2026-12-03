using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using Sparkle.SparkleCode.MaskSystem;

namespace Sparkle.SparkleCode.KeywordLogic;

internal static class TemporaryTrick
{
    private static readonly HashSet<CardModel> TemporaryCards = [];

    public static void Apply(CardModel card)
    {
        if (card.Keywords.Contains(SparkleKeywords.Trick))
        {
            MainFile.Logger.Warn("\nI have royally fucked up somewheeere!!!\nBut in all honesty should never reach here", 2);
            return;
        }

        CardCmd.ApplyKeyword(card, SparkleKeywords.Trick);

        TemporaryCards.Add(card);
    }

    public static void Clear()
    {
        foreach (var card in TemporaryCards)
        {
            if (card.Keywords.Contains(SparkleKeywords.Trick))
            {
                CardCmd.RemoveKeyword(card, SparkleKeywords.Trick);
            }
        }
        TemporaryCards.Clear();
    }
}

