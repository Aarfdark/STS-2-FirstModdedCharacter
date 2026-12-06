// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MyFirstCharacter.MyFirstCharacterCode.Cards;
// using MyFirstCharacter.MyFirstCharacterCode.Powers;
//
// namespace MyFirstCharacter.MyFirstCharacterCode.Cards;
//
// public class CollateralDamage() : MyFirstCharacterCard(3,
//     CardType.Power, CardRarity.Rare,
//     TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<CollateralDamagePower>(1)];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await PowerCmd.Apply<CollateralDamagePower>(choiceContext, Owner.Creature,
//             DynamicVars["CollateralDamagePower"].BaseValue, Owner.Creature, this);
//     }
//
//     protected override void OnUpgrade()
//     {
//         EnergyCost.UpgradeBy(-1);
//     }
// }