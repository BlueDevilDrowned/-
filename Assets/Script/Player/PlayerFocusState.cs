using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFocusState : PlayerGroundedState
{
    public Soul soul;
    PlayerInjure playerInjure;
    public float FocusTime=0;
    public PlayerFocusState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        soul=player.gameObject.GetComponent<PlayerInjure>().soul;   
        playerInjure=player.gameObject.GetComponent<PlayerInjure>();
    }
    public override void Update()
    {
        if(Input.GetKeyUp(KeyCode.CapsLock)||soul.soul<30)
        {
            player.stateMachine.ChangeState(player.idleState);
        }
        else
        {
            FocusTime += Time.deltaTime;
            if(FocusTime>1)
            {
                FocusTime=0;
                Recover();
                //sound
                SoundManager.instance.PlaySound(Gloable.PlayerRecover,2f);
            }
        }
    }
    public override void Exit()
    {
        base.Exit();
        FocusTime=0;
    }
    public void Recover()
    {
        playerInjure.Health++;
        soul.Add(1);
        soul.soul-=30;
    }
}
