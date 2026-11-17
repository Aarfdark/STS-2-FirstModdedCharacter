// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.Entities.Creatures;
// using MegaCrit.Sts2.Core.Entities.Players;
// using MegaCrit.Sts2.Core.Factories;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Saves.Runs;
// using MyFirstCharacter.MyFirstCharacterCode.Cards;
//
// [Pool(typeof(ColorlessCardPool))]
// namespace MyFirstCharacter.MyFirstCharacterCode.Cards;
//
// public class DrinkingProblem() : MyFirstCharacterCard(2,
//     CardType.Skill, CardRarity.Rare,
//     TargetType.Self)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [
//         new DynamicVar("Increase", 1),
//         new EnergyVar(1),
//     ];
//     public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
//     private int _increasedEnergy
//     [SavedProperties.SavedProperty<>]
//     public int IncreasedEnergy
//     {
//         get => this._increasedEnergy;
//         set
//         {
//             this.AssertMutable();
//             this._increasedEnergy = value;
//         }
//     }
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         int intValue = DynamicVars["Increase"].IntValue;
//         
//     }
//     
//     private void BuffFromPlay(int extraBlock)
//     {
//         this.IncreasedBlock += extraBlock;
//         this.UpdateBlock();
//     }
//
//     public override async Task AfterPotionUsed(PotionModel potion, Creature? target)
//     {
//         EnergyCost.AddThisCombat(-DynamicVars.Energy.IntValue);
//     }
//
//     protected override void OnUpgrade()
//     {
//         
//     }
// }