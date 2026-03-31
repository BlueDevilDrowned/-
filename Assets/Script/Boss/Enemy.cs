using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int Hp;
    
    void Start()
    {
        
    }

   
    void Update()
    {
        
    }
    public virtual void Injure(int damage )
    {
        Hp -= damage;
        Flash(this);

    }
    static public void Flash(Enemy enemy)
    {
        if(enemy.gameObject.TryGetComponent<Flash>(out Flash flash))
        {
            flash.Blink();
            //Debug.Log("Enemy Injured!");
        }
        
    }
}
