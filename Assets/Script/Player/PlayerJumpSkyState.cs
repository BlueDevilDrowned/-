using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerJumpSkyState : PlayerAirState
{
    public PlayerJumpSkyState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        LoopSoundManager.instance.PlaySound(Gloable.PlayerFalling);
        
    }
    public override void Update()
    {
        base.Update();
        if(player.isGrounded)
        {
            stateMachine.ChangeState(player.idleState);
        }
        
        
        
    }
    public override void Exit()
    {
        base.Exit();
        LoopSoundManager.instance.StopBGM();
        
        

        
        
    }
}
