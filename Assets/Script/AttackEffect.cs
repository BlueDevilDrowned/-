using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackEffect : MonoBehaviour
{
    public int Type=0;
    public Animator anim;
    
    void Awake()
    {
        Type=Random.Range(0,2);
        
        
        switch(Type)
        {
            case 0:
            break;
            case 1:
            anim.SetTrigger("1");
            break;
        }
        Invoke("Exit",1);
    }

    
    void Exit()
    {
        gameObject.SetActive(false);
    }
}
