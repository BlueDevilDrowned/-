using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAttackEffect : MonoBehaviour
{
    public GameObject AttackEffect;
    public float AttackEffectTime=0;
    public Boss Boss;
    public int face=1;

    // Start is called before the first frame update
    void Start()
    {
        AttackEffect=this.gameObject;
        Boss=GameObject.FindGameObjectWithTag("Enemy").GetComponent<Boss>();
    }

    // Update is called once per frame
    void Update()
    {
        if(AttackEffect.transform.localScale.x<1||AttackEffect.transform.localScale.x<-1)
        {
            AttackEffect.transform.localScale+=new Vector3(face*1f,0.3f,0)*Time.deltaTime;
        }
        else
        {
            
            AttackEffect.transform.localScale=new Vector3(face*1f,1,1);
        }
        AttackEffect.transform.localPosition+=new Vector3(face*6f,0,0)*Time.deltaTime;
        AttackEffectTime+=Time.deltaTime;
        if(AttackEffectTime>4f)
        {
            AttackEffect.SetActive(false);
            AttackEffectTime=0;
        }
    }
    
}
