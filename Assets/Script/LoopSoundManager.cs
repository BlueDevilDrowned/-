using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopSoundManager : MonoBehaviour
{
   public static LoopSoundManager instance;

   private AudioSource audioSource;
   private Dictionary<string,AudioClip>dictAudio;
   private void Awake()
   {
        instance=this;
        audioSource=GetComponent<AudioSource>();
        dictAudio=new Dictionary<string, AudioClip>();


   }
    void Start()
    {
        
    }
    void Update()
    {
        
    }
    public AudioClip LoadAudio(string path)
    {
        return (AudioClip)Resources.Load(path);
    }
    private AudioClip GetAudio(string path)
    {
        if(!dictAudio.ContainsKey(path))
        {
            dictAudio[path]=LoadAudio(path);
        }
        return dictAudio[path];
    }
    public void PlayBGM(string path,float volume=1.0f)
    {
        audioSource.Stop();
        audioSource.clip=GetAudio(path);
        //Debug.Log(audioSource.clip);
        audioSource.Play();
    }
    public void StopBGM()
    {
        audioSource.Stop();
    }
    public void PlaySound(string path,float volume=1f)
    {
        //可叠加
        this.audioSource.PlayOneShot(LoadAudio(path),volume);
        //audioSource.volume=volume;
    }
    public void PlaySound(AudioSource audioSource,string path,float volume=1f)
    {
        audioSource.PlayOneShot(LoadAudio(path),volume);
        //audioSource.volume=volume;
    }

}
