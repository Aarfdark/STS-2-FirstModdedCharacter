// using MegaCrit.Sts2.Core.Combat;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.Entities.Creatures;
// using MegaCrit.Sts2.Core.Entities.Powers;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Logging;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Random;
// using MegaCrit.Sts2.Core.ValueProps;
// using MyFirstCharacter.MyFirstCharacterCode.Powers;
//
// namespace MyFirstCharacter.MyFirstCharacterCode.Powers;
//
// public class CollateralDamagePower() : MyFirstCharacterPower
// {
//     public override PowerType Type =>
//         PowerType.Buff;
//
//     public override PowerStackType StackType =>
//         PowerStackType.Counter;
//
//     protected override object InitInternalData() => new Data();
//     
//     private class Data
//     {
//         public readonly Dictionary<CardModel, int> CardPosition = new();
//     }
//     
//     public override async Task BeforeCardPlayed(CardPlay cardPlay)
//     {
//         if (Owner.Player == null)
//             return;
//         var hand = PileType.Hand.GetPile(Owner.Player).Cards.ToList();
//         for (int i = 0; i < hand.Count; ++i)
//         {
//             if (hand[i] == cardPlay.Card)
//             {
//                 GetInternalData<Data>().CardPosition.Add(cardPlay.Card, i);
//                 Log.Info("POSITION OF CARD JUST PLAYED:"+GetInternalData<Data>().CardPosition.GetValueOrDefault(cardPlay.Card));
//             }
//         }
//     }
//
//     public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
//     {
//         int cardPos = GetInternalData<Data>().CardPosition.GetValueOrDefault(cardPlay.Card);
//         if (!GetInternalData<Data>().CardPosition.Remove(cardPlay.Card, out int _) || Owner.Player == null)
//             return;
//
//         if (Owner.CombatState == null)
//             return;
//         
//         await Cmd.CustomScaledWait(0.1f, 0.2f);
//         Rng combatTargets = Owner.Player.RunState.Rng.CombatTargets;
//         ICombatState combatState = Owner.CombatState;
//         object items = (combatState != null ? combatState.HittableEnemies : null) ?? Array.Empty<Creature>();
//         Creature? target = combatTargets.NextItem((IEnumerable<Creature>) items);
//         if (target == null)
//             return;
//         VfxCmd.PlayOnCreatureCenter(target, "vfx/vfx_attack_blunt");
//         await CreatureCmd.Damage(choiceContext, target, cardPos, ValueProp.Unpowered, this.Owner);
//     }
// }