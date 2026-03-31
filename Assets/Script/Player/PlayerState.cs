using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState
{
    protected PlayerStateMachine stateMachine;
    protected Player player;
    protected float xInput;
    private string animBoolName;
    protected float DashTime=0;
    protected float AttackTime=0;

    public PlayerState(Player _player,PlayerStateMachine _stateMachine,string _animBoolName)
    {
        player = _player;
        stateMachine = _stateMachine;
        animBoolName = _animBoolName;
        
    }

    public virtual void Enter()
    {
       //Debug.Log("Enter " + animBoolName);
       player.anim.SetBool(animBoolName, true);
    }
    public virtual void Update()
    {
        //Debug.Log("Update " + animBoolName);
        
        //
        xInput = Input.GetAxisRaw("Horizontal");
        //attack
        if(AttackTime<0.1)
        {
            AttackTime += Time.deltaTime;

        }
        if(Input.GetKeyDown(KeyCode.J))
        {
            AttackTime=0;
            if(Input.GetKeyDown(KeyCode.J)&&Input.GetKey(KeyCode.W))
            {
                stateMachine.ChangeState(player.upAttackState);
            }
            else if(Input.GetKeyDown(KeyCode.J)&&!Input.GetKey(KeyCode.S))
            {
                stateMachine.ChangeState(player.xAttackState);
            }
        }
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
    public virtual void Exit()
    {
        //Debug.Log("Exit " + animBoolName);
        player.anim.SetBool(animBoolName, false);
    }
}

