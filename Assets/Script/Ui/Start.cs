using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using Unity.Collections.LowLevel.Unsafe;

public class StartButton : MonoBehaviour
{
    public CanvasGroup Black;
    public bool ChangeBoss=false;
    public void Sound()
    {
        SoundManager.instance.PlaySound(Gloable.UIConfirmAudio);
    }
    public void StartGame()
    {
        ChangeBoss=true;
    }
    void Start()
    {
       Black.alpha = 0;
    }
    void Update()
    {
        if(ChangeBoss)
        {
            Black.alpha += Time.deltaTime;
            if (Black.alpha >= 1)
            {
                SceneManager.LoadScene("Boss");
                SceneManager.UnloadSceneAsync("Start");
            }
        }
        
    }
    
}
