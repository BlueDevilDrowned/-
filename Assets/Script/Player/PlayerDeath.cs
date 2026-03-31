using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDeath : PlayerState
{
    public PlayerDeath(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        SoundManager.instance.PlaySound(Gloable.PlayerDeath);
        BGMManager.instance.StopBGM();
        //
        player.exit.Menu();
    }
    public override void Update()
    {
        
    }
    public override void Exit()
    {
        base.Exit();
    }
}
