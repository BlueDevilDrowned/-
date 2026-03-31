using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInjure : MonoBehaviour
{
    public int _Health=3;
    public int Health
    {
        get { return _Health; }
        set
        {
            if(value<=0)
            {
                
                _Health = 0;
                if(player.stateMachine.currentState!=player.deathState)
                {
                    player.stateMachine.ChangeState(player.deathState);
                }
            }
            else
            {
                
                _Health = value;
            }
        }
    }
    public Player player;
    public float time=-1f;
    public GameObject injureEffect;
    public float CantInjureTime=0.5f;
    public float InjureTime=0.5f;
    public Soul soul;
    void Start()
    {
        player=GetComponent<Player>();
        if(injureEffect==null)
        {
            injureEffect=GameObject.Find("InjureEffect");
        }
        
        
    }

    
    void Update()
    {
        if(time<0.5&&time>=0)
        {
            time+=Time.unscaledDeltaTime;
        }
        if(time>0.5f)
        {
            TimeRecover();
            time=-1;
            
        }
        //
        if(CantInjureTime<InjureTime)
        {
            CantInjureTime+=Time.deltaTime;
        }
    }
    public void Injure(int damage)
    {
        if(CantInjureTime>=InjureTime&&player.stateMachine.currentState!=player.deathState)
        {
            player.stateMachine.ChangeState(player.injureState);
            Time.timeScale=0;
            time=0f;
            Health -= damage;
            //声音处理
            SoundManager.instance.PlaySound(Gloable.PlayerInjured);
            //
            Debug.Log("Health:"+Health);
            //effect
            injureEffect.SetActive(true);
            CantInjureTime=0;
            soul.SubTract(1);
            if(Health<=0)
            {
                //Death
            }
        }

    }
    public void TimeRecover()
    {
        //Debug.Log("TimeRecover");
        Time.timeScale=1;
        //player.stateMachine.ChangeState(player.idleState);
    }
    public void Death()
    {
        
    }
}
