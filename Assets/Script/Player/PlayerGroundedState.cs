using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState :PlayerState
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        
    }
    public override void Update()
    {
        base.Update();
        
        //jump
        if(player.isGrounded==false)
        {
            stateMachine.ChangeState(player.jumpSkyState);
        }
        else if(player.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            stateMachine.ChangeState(player.jumpState);
        }
        //Foocus
        if(Input.GetKey(KeyCode.CapsLock)&&player.gameObject.GetComponent<PlayerInjure>().soul.soul>=30)
        {
            stateMachine.ChangeState(player.focusState);
        }
        
        
    }
    public override void Exit()
    {
        base.Exit();
        
    }
}
