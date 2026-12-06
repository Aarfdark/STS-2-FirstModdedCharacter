using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MyFirstCharacter.MyFirstCharacterCode.Powers;

namespace MyFirstCharacter.MyFirstCharacterCode.Powers;

public class IndecisivenessPower() : MyFirstCharacterPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    // public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    private bool _flag;
    
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != Owner.Player || Owner.Player.PlayerCombatState == null)
            return;
        if (Owner.Player.PlayerCombatState.TurnNumber % 2 == 1)
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner,
                Amount, Owner, null);
        if (Owner.Player.PlayerCombatState.TurnNumber % 2 == 0)
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner,
                Amount, Owner, null);
        
        _flag = true;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!_flag || Owner.Player == null || Owner.Player.PlayerCombatState == null)
            return;
        if (Owner.Player.PlayerCombatState.TurnNumber % 2 == 1)
            await PowerCmd.Apply<StrengthPower>(choiceContext, Owner,
                -Amount, Owner, null);
        if (Owner.Player.PlayerCombatState.TurnNumber % 2 == 0)
            await PowerCmd.Apply<DexterityPower>(choiceContext, Owner,
                -Amount, Owner, null);

        _flag = false;
    }
}