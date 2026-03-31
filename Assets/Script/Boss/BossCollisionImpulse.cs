using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    private CinemachineImpulseSource impulseSource;
    void Start()
    {
        impulseSource=GetComponent<CinemachineImpulseSource>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void TriggerCameraHardShake()
    {
        if(impulseSource!=null)
        {
            impulseSource.GenerateImpulse(new Vector3(0,-1,0));
        }
        //
        SoundManager.instance.PlaySound(Gloable.FalseKingStrikeGround);
        CreateFireBall(2);
    }
    public void TriggerCameraUpSoftShake()
    {
        if(impulseSource!=null)
        {
            impulseSource.GenerateImpulse(new Vector3(0,-0.5f,0));
        }
        SoundManager.instance.PlaySound(Gloable.FalseKingJumpAudio);
        CreateFireBall(1);
    }
     public void TriggerCameraDownSoftShake()
    {
        if(impulseSource!=null)
        {
            impulseSource.GenerateImpulse(new Vector3(0,-0.5f,0));
        }
        SoundManager.instance.PlaySound(Gloable.FalseKingLandAudio);
        CreateFireBall(1);
    }
    public GameObject fireBall;
    public void CreateFireBall(int num)
    {
       for(int i=0;i<num;i++)
        {
            int random=Random.Range(9,25);
            int randomy=Random.Range(9,16);
            GameObject fire=Instantiate(fireBall);
            fire.SetActive(true);
            fire.transform.position=new Vector3(random,randomy,0);
        }
    }
}
