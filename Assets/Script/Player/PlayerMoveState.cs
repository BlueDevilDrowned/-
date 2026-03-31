using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMoveState : PlayerGroundedState
{
    
    public PlayerMoveState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        LoopSoundManager.instance.PlaySound(Gloable.PlayerRun);
        
    }
    public override void Update()
    {
        base.Update();

        //
        player.VMove=new Vector2(xInput * player.MoveSpeed, player.VMove.y);
        player.ChanegSpeed(player.VMove);
        //状态切换+转身
        if(xInput == 0)
        {
            stateMachine.ChangeState(player.idleState);
        }
        else if(xInput<0)
        {
            player.transform.localScale = new Vector3(1, 1, 1);
            player.face=1;
        }
        else if(xInput>0)
        {
            player.transform.localScale = new Vector3(-1, 1, 1);
            player.face=-1;
        }
        
    }
    public override void Exit()
    {
        base.Exit();
        LoopSoundManager.instance.StopBGM();
    }
}
