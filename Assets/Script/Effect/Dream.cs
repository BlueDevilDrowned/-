using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Dream : MonoBehaviour
{
    // Start is called before the first frame update

    void Awake()
    {
        if(gameObject.TryGetComponent<Transparent>(out Transparent transparent))
        {
            Debug.Log("Dream");
            transparent.Clear();
        }
    }

}
