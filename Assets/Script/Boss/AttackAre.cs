using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackAre : MonoBehaviour
{
   public PolygonCollider2D attack;
   
    void Start()
    {
        if(attack == null)
        {
            attack=GetComponent<PolygonCollider2D>();
        }
        
    }
    //
    void OnTriggerEnter2D(Collider2D others)
    {
        Debug.Log("enter"+others.gameObject.name);
        //playerdamage
        PlayerInjure playerInjure = others.GetComponentInParent<PlayerInjure>();

        if (playerInjure != null)
        {
            Debug.Log("player");
            playerInjure.Injure(1);

        }
    }

    public void Close()
    {
        attack.enabled=false;
    }
}
