using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirState : PlayerState
{
    public PlayerAirState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        
    }
    public override void Update()
    {
        base.Update();
        
        //
        player.VMove=new Vector2(xInput * player.MoveSpeed, player.rb.velocity.y);
        player.ChanegSpeed(player.VMove);
        //转身
        
        if(xInput<0)
        {
            player.transform.localScale = new Vector3(1, 1, 1);
            player.face=1;
        }
        else if(xInput>0)
        {
            player.transform.localScale = new Vector3(-1, 1, 1);
            player.face=-1;
        }
        //下攻击
        if(Input.GetKeyDown(KeyCode.J)&&Input.GetKey(KeyCode.S))
        {
            stateMachine.ChangeState(player.downAttackState);
        }
        //
        //Dash
        if(DashTime<0.8)
        {
            DashTime += Time.deltaTime;
        }
        if(Input.GetKeyDown(KeyCode.LeftShift))
        {
            stateMachine.ChangeState(player.dashState);
            DashTime=0;
        }
    }
    public override void Exit()
    {
        base.Exit();
        
    }
}
