using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MyFirstCharacter.MyFirstCharacterCode.Keywords;
using MyFirstCharacter.MyFirstCharacterCode.Powers;

namespace MyFirstCharacter.MyFirstCharacterCode.Powers;

public class AdHocPower() : MyFirstCharacterPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterAutoPostPlayPhaseEntered(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || PileType.Hand.GetPile(Owner.Player).IsEmpty)
            return;
        var hand = PileType.Hand.GetPile(Owner.Player);
        for (int i = 0; i < Amount; ++i)
        {
            CardModel? card = Owner.Player.RunState.Rng.CombatCardSelection
                .NextItem(hand.Cards
                    .Where(c => !c.Keywords.Contains(DangerKeywords.Discount))
                );
            if (card != null)
                card.AddKeyword(DangerKeywords.Discount);
        }
    }
}