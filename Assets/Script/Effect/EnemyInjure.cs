using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyInjure : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        Invoke("Destroy",1.5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Destroy()
    {
        Destroy(gameObject);
    }
}
