// using BaseLib.Abstracts;
// using BaseLib.Extensions;
// using BaseLib.Utils;
// using Godot;
// using MegaCrit.Sts2.Core.Entities.Ancients;
// using MegaCrit.Sts2.Core.Events;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Models.Relics;
//
// namespace MyFirstCharacter.MyFirstCharacterCode.Ancients;
//
// public class Allie : CustomAncientModel
// {
//     public override Color ButtonColor => new Color(248, 157, 192, 0.8f);
//     public override Color DialogueColor => new Color("F89DC0");
//
//     public override bool IsValidForAct(ActModel act) => act.ActNumber() == 2;
//
//     protected override OptionPools MakeOptionPools => new(
//         MakePool(
//             AncientOption<WongoCustomerAppreciationBadge>(),
//             AncientOption<WongoCustomerAppreciationBadge>(),
//             AncientOption<WongoCustomerAppreciationBadge>()
//         ),
//         MakePool(
//             AncientOption<Circlet>(),
//             AncientOption<Circlet>(),
//             AncientOption<Circlet>()
//         ),
//         MakePool(
//             AncientOption<FakeMerchantsRug>(),
//             AncientOption<FakeMerchantsRug>(),
//             AncientOption<FakeMerchantsRug>()
//         )
//     );
// }