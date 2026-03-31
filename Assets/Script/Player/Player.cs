using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{
    //
    public PlayerStateMachine stateMachine { get; private set; }
    
    public PlayerIdleState idleState{ get; private set; }
  
    public PlayerMoveState moveState{get; private set; }
    public PlayerJump jumpState{get; private set; }
    public PlayerJumpSkyState jumpSkyState{get; private set; }
    public PlayerXAttack xAttackState{get; private set; }
    public PlayerUpAttack upAttackState{get; private set; }
    public PlayerDownAttackState downAttackState{get; private set; }
    public DashState dashState{get;private set;}
    public PlayerInjureState injureState{get; private set; }
    public PlayerFocusState focusState{get; private set; }
    public PlayerDeath deathState{get; private set; }
    //
    public Animator anim{ get; private set; }
    
    public Rigidbody2D rb { get; private set; }
    //effect
    public GameObject AttackEffect;
    protected Vector3 AttackEffectPosition1;
    protected Vector3 AttackEffectPosition2=new Vector3(0,0,-2);
    public Animator AttackEffectAnimator;

    //
    [SerializeField]
    public float MoveSpeed =5f;
    public float JumpSpeed=10f;
    public float DashSpeed=100;
    public Vector2 VMove = Vector2.zero;
    public Vector2 VMoveLast=Vector2.zero;
    public Vector2 VOther=Vector2.zero;
    public Vector2 V= Vector2.zero;
    public bool isGrounded;
    public Transform foot;
    public int face=1;
    public ExitButton exit;
    

    private void Awake()
    {
        stateMachine = new PlayerStateMachine();
        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        jumpState = new PlayerJump(this, stateMachine, "Jump");
        jumpSkyState = new PlayerJumpSkyState(this, stateMachine, "JumpSky");
        xAttackState = new PlayerXAttack(this, stateMachine, "xAttack");
        upAttackState = new PlayerUpAttack(this, stateMachine, "UpAttack");
        downAttackState = new PlayerDownAttackState(this, stateMachine, "DownAttack");
        dashState=new DashState(this,stateMachine,"Dash");
        injureState=new PlayerInjureState(this,stateMachine,"Injure");
        focusState=new PlayerFocusState(this,stateMachine,"Focus");
        deathState=new PlayerDeath(this,stateMachine,"Death");

    }
    private void Start()
    {
        anim=GetComponentInChildren<Animator>();
        AttackEffectAnimator=AttackEffect.GetComponent<Animator>();
        rb=GetComponent<Rigidbody2D>();
        stateMachine.Initalize(idleState);
    }
    void FixedUpdate()
    {
       //速度处理
       
        
        
    }
    private void Update()
    {
        stateMachine.currentState.Update();
        //特效位置修正
        AttackEffectPosition1=transform.position;
        AttackEffect.transform.position=AttackEffectPosition1+AttackEffectPosition2;
        
    }
    //
    public void ChanegSpeed(Vector2 VSpeed)
    {
        rb.velocity=VSpeed;
    }
    
    
    //foot

    private void OnTriggerEnter2D(Collider2D other)
    {
        
            if(other.gameObject.tag=="Ground")
            {
                isGrounded=true;
                
                
            }

       
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag=="Ground")
        {
            isGrounded=false;
            
        }
    }
    public void XAttack()
    {
        AttackEffect.transform.localScale=new Vector3(face,1,1);
        AttackEffectPosition2=new Vector3(-face*1f,0,-2);
        AttackEffectAnimator.SetTrigger("xAttack");
    }
    public void UpAttack()
    {
        AttackEffect.transform.localScale=new Vector3(face,1,1);
        AttackEffectPosition2=new Vector3(0,1f,-2);
        AttackEffectAnimator.SetTrigger("UpAttack");
    }
    public void DownAttack()
    {
        AttackEffect.transform.localScale=new Vector3(face,1,1);
        AttackEffectPosition2=new Vector3(0,-1f,-2);
        AttackEffectAnimator.SetTrigger("DownAttack");
    }
    public void JumpDown()
    {
        SoundManager.instance.PlaySound(Gloable.PlayerSoftLand);
    }
    
    
}
