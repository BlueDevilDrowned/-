using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StunChildCollider : BossChildCollider
{
    public int realHealth=10;
    public GameObject ps;
    public GameObject Hit;
    public int damagenum=0;
    public GameObject water;
    
    public  override void Injure(int damage)
    {
        if(realHealth<=0)
        {
            SoundManager.instance.PlaySound(Gloable.FalseKnightDeathAudio);
            boss.stateMachine.ChangeState(boss.deathState);
            Debug.Log("death");
            Enemy.Flash(boss);
            //粒子效果
            GameObject temp=GameObject.Instantiate(water,transform.position,Quaternion.identity);
            temp.transform.position-=new Vector3(0,0,1);
            temp.SetActive(true);
            GameObject temp1=GameObject.Instantiate(Hit,transform.position,Quaternion.identity);
            temp1.SetActive(true);
            
        }
        else
        {
        
            realHealth-=damage;
            damagenum+=damage;
           if(damagenum>=10)
            {
                 boss.stateMachine.ChangeState(boss.idleState);
                boss.transform.GetChild(2).gameObject.SetActive(true);
                Debug.Log(boss.transform.GetChild(2).name);
                gameObject.SetActive(false);
                damagenum = 0;
            }
            Enemy.Flash(boss);
            //sound
            SoundManager.instance.PlaySound(Gloable.FalseKingStunInjure);
            SoundManager.instance.PlaySound(Gloable.EnemyDamageAudio);
            //粒子效果
            GameObject temp=GameObject.Instantiate(ps,transform.position,Quaternion.identity);
            temp.SetActive(true);
            GameObject temp1=GameObject.Instantiate(Hit,transform.position,Quaternion.identity);
            temp1.SetActive(true);

        }
        
    }
}
