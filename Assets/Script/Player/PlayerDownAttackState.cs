using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDownAttackState : PlayerAirState
{
    public PlayerDownAttackState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        player.anim.SetTrigger("DownAttack");
        SoundManager.instance.PlaySound(Gloable.AttackAir);
    }
    public override void Update()
    {
        stateMachine.ChangeState(player.idleState);
        
        //
        
        
    }
    public override void Exit()
    {
        
        
    }
}
