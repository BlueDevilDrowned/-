using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossDeathState : BossState
{
    public GameObject head;
    public BossDeathState(Boss _boss, BossStateMachine _stateMachine, string _animBoolName) : base(_boss, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        boss.currentBossState=E_BossState.Death;
        //
        head=boss.transform.GetChild(0).gameObject;
        head.SetActive(true);
        BGMManager.instance.StopBGM();
        boss.GameEnd();
        
    }
    public override void Update()
    {
        
    }
    public override void Exit()
    {
        base.Exit();
    }
}
