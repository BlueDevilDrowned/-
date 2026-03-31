using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public enum E_BossState
{
    Idle,
    LongAttack,
    JumpAttack,
    LastingAttack,
    Stun,
    
    Death,
    Enter,
}
public class Boss : Enemy
{
    public int health=20;
    public int Maxhealth=20;
   
    public Animator anim;
    public BossStateMachine stateMachine=new BossStateMachine();
    public BossIdleState idleState;
    protected BossLongAttackState longAttackState;
    protected BossJumpAttackState jumpAttackState;
    protected BossLastingAttackState lastingAttackState;
    protected BossLastingAttackTime lastingAttackTimeState;
    public BossStunState stunState;
    public BossDeathState deathState;
    public BossEnterState enterState;
    public float BossTime=0;
    public E_BossState currentBossState=E_BossState.Idle;
    public Rigidbody2D rb;
    public Player player;
    public GameObject AttackEffect;
    public GameObject AttackEffect1;
    public int LastingAttackTime=0;
    [SerializeField]
    public float JumpForce=10f; 
    public int face=1;
    void Start()
    {
        player=GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        idleState = new BossIdleState(this, stateMachine, "Idle");
        longAttackState = new BossLongAttackState(this, stateMachine, "LongAttack");
        jumpAttackState = new BossJumpAttackState(this, stateMachine, "JumpAttack");
        lastingAttackState = new BossLastingAttackState(this, stateMachine, "LastingAttack");
        lastingAttackTimeState=new BossLastingAttackTime(this, stateMachine, "LastingAttackTime");
        stunState = new BossStunState(this, stateMachine, "Stun");
        deathState = new BossDeathState(this, stateMachine, "Death");
        enterState=new BossEnterState(this, stateMachine, "Enter");
        rb=GetComponent<Rigidbody2D>();
        stateMachine.Initalize(enterState);
        currentBossState=E_BossState.Enter;
        Hp=100;
        
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(stateMachine.currentState);
        stateMachine.currentState.Update();
        //随机行为
        //Debug.Log("update没有问题");
        if(player.stateMachine.currentState!=player.deathState)
        {
            RandomAttack();
        }
    }
    public void RandomAttack()
    {
        if(currentBossState==E_BossState.Idle)
        {
            BossTime += Time.deltaTime;
            if(BossTime>=0.5)
            {
                Turn();
                int random=Random.Range(1,7);
                if(random<4)
                {
                    currentBossState=E_BossState.JumpAttack;
                }
                else if(random<5)
                {
                    currentBossState=E_BossState.LastingAttack;
                }
                else
                {
                    currentBossState=E_BossState.LongAttack;
                }
               
                switch(currentBossState)
                {
                    case E_BossState.Idle:
                        stateMachine.ChangeState(idleState);
                        break;
                    case E_BossState.LongAttack:
                        stateMachine.ChangeState(longAttackState);
                        RunTime=2;
                        break;
                    case E_BossState.JumpAttack:
                        stateMachine.ChangeState(jumpAttackState);
                        break;
                    case E_BossState.LastingAttack:
                        stateMachine.ChangeState(lastingAttackState);
                        LastingAttackTime=8;
                        
                        break;
                }
                BossTime=0;
            }
        }
    }
    public override void Injure(int damage)
    {
        health-=damage;
        Flash(this);
        SoundManager.instance.PlaySound(Gloable.FalseKingDamageAudio);

    }
    
    public void JumpAddSpeed()
    {
        SoundManager.instance.PlaySound(Gloable.GetBossAttackAudio());
        rb.velocity+=new Vector2(0, JumpForce);
        float xSpeed=(player.transform.localPosition.x-transform.localPosition.x)/(JumpForce)*15;
        rb.velocity+=new Vector2(xSpeed, 0);
    }
    public void JumpToBehind()
    {
        rb.velocity+=new Vector2(-3*face, JumpForce);
        SoundManager.instance.PlaySound(Gloable.GetBossAttackAudio());
    }
    public void FinishJumpAttack()
    {
        
        if(stateMachine.currentState!=stunState)
        {
            stateMachine.ChangeState(idleState);
        }
        
    }
    public void Recover()
    {
        if(stateMachine.currentState!=stunState)
        {
            currentBossState=E_BossState.Idle;
            stateMachine.ChangeState(idleState);
            Turn();
        }
    }
    public void Turn()
    {
        //转身
        float direction=player.transform.localPosition.x-transform.localPosition.x;
        if(direction>0)
        {
            if(face==-1)
            {
                transform.localPosition+=new Vector3(-2,0,0);
            }
            transform.localScale=new Vector3(1,1,1);
            face=1;
        }
        else
        {
            if(face==1)
            {
                transform.localPosition+=new Vector3(2,0,0);
            }
            transform.localScale=new Vector3(-1,1,1);
            face=-1;
            
        }
    }
    int RunTime=2;
    public void Run()
    {
        if(stateMachine.currentState!=stunState)
        {
            SoundManager.instance.PlaySound(Gloable.GetBossAttackAudio());
            if(AttackEffect.activeSelf==false)
            {
                AttackEffect.SetActive(true);
                AttackEffect.transform.localScale=new Vector3(0,1,1);
                AttackEffect.transform.localPosition=transform.localPosition+new Vector3(face*3f,1.5f,0);
                
                AttackEffect.GetComponent<BossAttackEffect>().face=face;
            }
            else
            {
                AttackEffect1.SetActive(true);
                AttackEffect1.transform.localScale=new Vector3(0,1,1);
                AttackEffect1.transform.localPosition=transform.localPosition+new Vector3(face*3f,1.5f,0);
                AttackEffect1.GetComponent<BossAttackEffect>().face=face;
            }
            RunTime--;
       
            if(RunTime==0)
            {
                stateMachine.ChangeState(idleState);
                RunTime=2;
                BossTime=-1;
            }
        }

    }
    public void LastingAttack()
    {
        if(stateMachine.currentState!=stunState)
        {
            stateMachine.ChangeState(lastingAttackTimeState);
            if(LastingAttackTime>0)
            {
                LastingAttackTime--;
                if(LastingAttackTime%2==0)
                {
                    SoundManager.instance.PlaySound(Gloable.GetBossAttackAudio());
                }
            }
            else
            {
                stateMachine.ChangeState(idleState);
                BossTime=-1;
            }
        }
       
    }
    public void TurnToBack()
    {
       
            if(face==-1)
            {
                transform.localPosition+=new Vector3(-2,0,0);
            
                transform.localScale=new Vector3(1,1,1);
                face=1;
            }
            else if(face==1)
            {
                transform.localPosition+=new Vector3(2,0,0);
            
                transform.localScale=new Vector3(-1,1,1);
                face=-1;
            }
            
        
    }
    public void GameEnd()
    {
        Invoke("EndGame",3);
    }
    public void EndGame()
    {
        player.exit.Menu();
    }
}
