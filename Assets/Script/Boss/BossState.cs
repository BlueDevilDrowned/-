using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossState
{
   protected BossStateMachine stateMachine;
    protected Boss boss;
    public string animBoolName;
    

    public BossState(Boss _boss,BossStateMachine _stateMachine,string _animBoolName)
    {
        boss = _boss;
        stateMachine = _stateMachine;
        animBoolName = _animBoolName;
        
    }

    public virtual void Enter()
    {
       //Debug.Log("Enter " + animBoolName);
       boss.anim.SetBool(animBoolName, true);
    }
    public virtual void Update()
    {
        //Debug.Log("Update " + animBoolName);

        

    }
    public virtual void Exit()
    {
        //Debug.Log("Exit " + animBoolName);
        boss.anim.SetBool(animBoolName, false);
    }
}
