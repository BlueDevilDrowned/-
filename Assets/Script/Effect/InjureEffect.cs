using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InjureEffect : MonoBehaviour
{
    public GameObject player;
    void Awake()
    {
        if(player==null)
        {
            player= GameObject.Find("Player");
            Debug.Log("Player is null");
        }
       transform.position=player.transform.position;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void End()
    {
        gameObject.SetActive(false);
    }
}
