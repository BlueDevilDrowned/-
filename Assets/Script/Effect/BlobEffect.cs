using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlobEffect : MonoBehaviour
{
    ParticleSystem ps;
    public GameObject BlobEnd;
    public int num;
    List<ParticleSystem.Particle>EnterList = new List<ParticleSystem.Particle>();
    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        
        num=ps.main.maxParticles;
    }
    private void OnParticleTrigger()
    {
        int numEnter=ps.GetTriggerParticles(ParticleSystemTriggerEventType.Enter,EnterList);
        for(int i=0;i<numEnter;i++)
        {
            ParticleSystem.Particle p =EnterList[i];
            GameObject B=GameObject.Instantiate(BlobEnd);
            B.transform.position =p.position;
            B.transform.localScale*=p.startSize*2;
            B.SetActive(true);
            p.remainingLifetime = -1;
            
            num--;
            //Debug.Log("BlobEffect"+p.position);
        }
        EnterList.Clear();
        ps.SetTriggerParticles(ParticleSystemTriggerEventType.Enter,EnterList);
    }
    void Update()
    {
        if(num<=0)
        {
            Destory();
        }
    }
    public void Destory()
    {
        Destroy(gameObject);
    }
}
