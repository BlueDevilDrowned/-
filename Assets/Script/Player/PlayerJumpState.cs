using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerJump : PlayerAirState
{
    public PlayerJump(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        player.VMove=new Vector2(player.VMove.x, player.JumpSpeed);
        player.ChanegSpeed(player.VMove);
        SoundManager.instance.PlaySound(Gloable.PlayerJump);
        
        
    }
    public override void Update()
    {
        base.Update();
        stateMachine.ChangeState(player.jumpSkyState);
        
        
        
        
        
    }
    public override void Exit()
    {
        base.Exit();
        
        
        
    }
}
