using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireBall : Enemy
{
    public float roatteSpeed = 10f;
    public float speed=10;
    public float SurviveTime = 0f;
    public GameObject ps;
    public GameObject Broken;
    public FireBall()
    {
        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.forward,roatteSpeed * Time.deltaTime);
        transform.position+=Vector3.down*speed*Time.deltaTime;
        SurviveTime+=Time.deltaTime;
        if(SurviveTime>10)
        {
            End();
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            GameObject.Find("Player").GetComponent<PlayerInjure>().Injure(1);
            End();
            
        }
        else if(other.CompareTag("Ground"))
        {
            End();
        }
        else if (other.CompareTag("PlayerEffect"))
        {
            End();
        }
        else if(other.CompareTag("Enemy"))
        {
            End();
        }
    }
    public void End()
    {
        GameObject temp=GameObject.Instantiate(ps,transform.position,Quaternion.identity);
        temp.SetActive(true);
        GameObject temp1= GameObject.Instantiate(Broken, transform.position, Quaternion.identity);
        temp1.SetActive(true);
        Destroy(gameObject);
    }
    
}
