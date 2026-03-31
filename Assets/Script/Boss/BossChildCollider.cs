using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BossChildCollider : Enemy
{
    public Boss boss;
    public override void Injure(int damage)
    {
        boss.Injure(damage);
        if(boss.health <= 0)
        {
            boss.health=boss.Maxhealth;
            boss.stateMachine.ChangeState(boss.stunState);
            //
            boss.transform.GetChild(1).gameObject.SetActive(true);
            //Debug.Log(boss.transform.GetChild(1).gameObject.name);
            gameObject.SetActive(false);
        }
    }
    

}
