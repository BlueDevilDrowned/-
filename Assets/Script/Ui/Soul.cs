using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Soul : MonoBehaviour
{
    public PlayerInjure player;
    public GameObject face;
    public int faceNum;
    public List<GameObject> faces;
    public Material material;
    public float soul
    {
        get
        {
            return _soul;
        }
        set
        {
            if(value>soulMax)
            {
                _soul=soulMax;
            }
            else if(value<0)
            {
                _soul=0;
            }
            else
            {
                _soul=value;
            }
        }
    }
    public float _soul;
    public float soulMax=100;
    // Start is called before the first frame update
    void Start()
    {


        if(player==null)
        {
            player=GameObject.Find("Player").GetComponent<PlayerInjure>();
        }
        faceNum=player.Health;
        //初始化
        for(int i=0;i<faceNum;i++)
        {
            GameObject newFace=Instantiate(face);
            newFace.transform.SetParent(transform);
            newFace.GetComponent<RectTransform>().localPosition=new Vector3(80+80*i,20,0);
            faces.Add(newFace);
        }
        

        
        
    }

    // Update is called once per frame
    void Update()
    {
        faceNum=player.Health;
        //设置soul
        
        material.SetFloat("_scale",soul/soulMax);
    }
    public void SubTract(int i)
    {
        if(faceNum>0)
        {
            for(int j=i;j>0;j--)
            {
                GameObject temp=faces[faces.Count-1];
                faces.RemoveAt(faces.Count-1);
                GameObject.Destroy(temp);
            }
        }

    }
    public void Add(int i)
    {
        
        for(int j=i;j>0;j--)
        {
            GameObject temp=GameObject.Instantiate(face);
            temp.transform.SetParent(this.gameObject.transform);
            temp.GetComponent<RectTransform>().localPosition=new Vector3(80+80*(faceNum-j+1),20,0);
            faces.Add(temp);
        }
    }
}
