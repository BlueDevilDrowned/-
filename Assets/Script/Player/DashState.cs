using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashState : PlayerState
{
    public float time=0f;
    public DashState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        player.rb.AddForce(new Vector2(player.DashSpeed*player.face*-1,0));
        player.ChanegSpeed(player.VMove);
        time=0;
        //
        SoundManager.instance.PlaySound(Gloable.Dash);

    }
    public override void Update()
    {
        if(time<0.18f)
        {
            time+=Time.deltaTime;
        }
        if(time>=0.18)
        {
            stateMachine.ChangeState(player.idleState);
            
        }
    }
    public override void Exit()
    {
        base.Exit();
    }
}
