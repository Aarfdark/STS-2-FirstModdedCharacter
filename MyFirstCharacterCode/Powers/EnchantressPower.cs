using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;
using MyFirstCharacter.MyFirstCharacterCode.Keywords;
using MyFirstCharacter.MyFirstCharacterCode.Powers;

namespace MyFirstCharacter.MyFirstCharacterCode.Powers;

public class EnchantressPower() : MyFirstCharacterPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    private List<EnchantmentModel> _possibleEnchantments =
    [
        ModelDb.Enchantment<Adroit>(),
        ModelDb.Enchantment<Corrupted>(),
        ModelDb.Enchantment<Glam>(),
        ModelDb.Enchantment<Inky>(),
        ModelDb.Enchantment<Instinct>(),
        ModelDb.Enchantment<Momentum>(),
        ModelDb.Enchantment<PerfectFit>(),
        ModelDb.Enchantment<RoyallyApproved>(),
        ModelDb.Enchantment<Sharp>(),
        ModelDb.Enchantment<Slither>(),
        ModelDb.Enchantment<Swift>(),
        ModelDb.Enchantment<SoulsPower>(),
        ModelDb.Enchantment<Sown>(),
        ModelDb.Enchantment<Spiral>(),
        ModelDb.Enchantment<Steady>(),
        ModelDb.Enchantment<Vigorous>(),
    ];
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player)
            return;
        for (int i = 0; i < Amount; ++i)
        {
            CardSelectorPrefs prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
            CardModel? card = (await CardSelectCmd.FromHand(choiceContext, Owner.Player, prefs,
                card => card.Type == CardType.Attack && card.Enchantment == null, this)).FirstOrDefault();
            if (card == null)
                return;

            int randIndex = Owner.Player.RunState.Rng.Niche.NextInt(_possibleEnchantments.Count);
            EnchantmentModel randEnchantment = _possibleEnchantments[randIndex].ToMutable();
            CardCmd.Enchant(randEnchantment, card, 1);
        }
    }
}