using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossStunState : BossState
{
    public BossStunState(Boss _boss, BossStateMachine _stateMachine, string _animBoolName) : base(_boss, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        boss.anim.SetTrigger("ToStun");
        //boss.anim.SetBool("Stun", true);
        boss.currentBossState=E_BossState.Stun;
        //AddForce
        int face=boss.player.transform.position.x-boss.transform.position.x>0?-1:1;
        boss.rb.velocity = Vector2.zero;
        boss.rb.AddForce(new Vector2(face*400, 400));
        //
        boss.BossTime=0;
        boss.LastingAttackTime=0;
        Debug.Log("Stun");
        
    }
    public override void Update()
    {
        base.Update();
    }
    public override void Exit()
    {
        base.Exit();
    }
}
