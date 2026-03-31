using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerControle : MonoBehaviour
{
    public Animator animator;
    public float RunSpeed=10f;
    public float WalkSpeed=5f;
    private float horizontalMove = 0f;
    private Rigidbody2D rb;
    public bool isGrounded;
    public GameObject foot;
    public int jumpFoce=2000;
    public int jumpMaxCount=1;
    private int jumpCount=0;
    bool canreturnground=true;
    
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        
            if(other.gameObject.tag=="Ground")
            {
                isGrounded=true;
                jumpCount=jumpMaxCount;
            }

       
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.tag=="Ground")
        {
            isGrounded=false;
        }
    }
    void FixedUpdate()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
       horizontalMove=Input.GetAxisRaw("Horizontal");
        if((Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.D))&&!(Input.GetKey(KeyCode.A)&&Input.GetKey(KeyCode.D)))
        {
            animator.SetBool("iswalk",true);
            if(Input.GetKey(KeyCode.LeftShift))
            {
                animator.SetBool("isrun",true);
            }
            else
            {
                animator.SetBool("isrun",false);
            }
        }
        if(Input.GetKey(KeyCode.A))
        {
            transform.localScale=new Vector3(1,1,1);
            
        }
        else if(Input.GetKey(KeyCode.D))
        {
            transform.localScale=new Vector3(-1,1,1);
            
        }
        else
        {
            animator.SetBool("iswalk",false);
            animator.SetBool("isrun",false);
        }
       
       
       if(horizontalMove!=0)
       {
           
           if(Input.GetKey(KeyCode.LeftShift))
            {
                rb.AddForce(new Vector2(horizontalMove*RunSpeed,0));
            }
            else
            {
                rb.AddForce(new Vector2(horizontalMove*WalkSpeed,0));
            }
       }
       //
       if(Input.GetKeyDown(KeyCode.Space)&&jumpCount>0)
       {
          
            rb.AddForce(new Vector2(0,jumpFoce));
            animator.SetBool("isjump",true);
            animator.SetTrigger("jump");
            jumpCount--;
            canreturnground=false;
            Invoke("ReturnGround",0.1f);
            
       }
       
       if(canreturnground&&isGrounded)
        {
            animator.SetBool("isjump",false);
        }

        if(Input.GetKeyDown(KeyCode.J))
        {
            animator.SetTrigger("attack");
        }
        
    }
    void ReturnGround()
    {
        canreturnground=true;
    }
    
}
