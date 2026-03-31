using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class door : MonoBehaviour
{
    public GameObject doorCollider;
    public GameObject boss;
    void Start()
    {
       if(doorCollider == null)
        {
             doorCollider=this.transform.GetComponentInChildren<BoxCollider>().gameObject;
             
        }
    }

    void Update()
    {
        
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            //Boss触发
            
            boss.SetActive(true);
            //
           doorCollider.SetActive(true);
           //BGM
           SoundManager.instance.PlaySound(Gloable.doorCloseAudio);
           BGMManager.instance.PlayBGM(Gloable.FalseKingAudio);
           Debug.Log("BGM");
           gameObject.GetComponent<BoxCollider2D>().enabled = false;
           
        }
    }
}
