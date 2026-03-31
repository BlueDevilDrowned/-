using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using Unity.Collections.LowLevel.Unsafe;

public class ExitButton : MonoBehaviour
{
    public CanvasGroup Black;
    public float time=0;
    public bool ChangeMenu=false;
    
    void Start()
    {
       Black.alpha = 1;
       time=0;
       ChangeMenu=false;
       
    }
    void Update()
    {
       
        if(time>0.5)
        {
           if(!ChangeMenu)
            {
                if(Black.alpha >0)
                {
                    Black.alpha -= Time.deltaTime;
                    
                }
            }
            if(ChangeMenu)
            {
                Black.alpha += Time.deltaTime;
                if(Black.alpha >= 1)
                {
                    SceneManager.LoadScene("Start");
                    SceneManager.UnloadSceneAsync("Boss");
                }
            }
        }
        else
        {
             time+=Time.deltaTime;
        }


        
        
    }
    public void Menu()
    {
        ChangeMenu=true;
        
    }
    
}
