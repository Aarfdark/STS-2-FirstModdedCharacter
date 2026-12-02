using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace MyFirstCharacter.MyFirstCharacterCode.Keywords;

public class Discount() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterAutoPostPlayPhaseEntered(PlayerChoiceContext choiceContext, Player? player)
    {
        if (player == null || PileType.Hand.GetPile(player).IsEmpty)
            return;
        var hand = PileType.Hand.GetPile(player);
        foreach (var card in hand.Cards)
        {
            if (card.Keywords.Contains(OctaviaDangerKeywords.Discount))
            {
                if (!card.EnergyCost.CostsX)
                    card.EnergyCost.AddUntilPlayed(-1);
            }
        }
    }
}