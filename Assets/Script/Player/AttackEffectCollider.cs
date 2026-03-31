using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AttackEffectCollider : MonoBehaviour
{
    public PolygonCollider2D XAttackCollider;
    public PolygonCollider2D UpAttackCollider;
    public PolygonCollider2D DownAttackCollider;
    public int damage=2;
    public GameObject effect;
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
    public void OpenXAttackCollider()
    {
        XAttackCollider.gameObject.SetActive(!XAttackCollider.gameObject.activeSelf);
    }
   
    public void OpenUpAttackCollider()
    {
        UpAttackCollider.gameObject.SetActive(!UpAttackCollider.gameObject.activeSelf);
    }
    
    public void OpenDownAttackCollider()
    {
        DownAttackCollider.gameObject.SetActive(!DownAttackCollider.gameObject.activeSelf);
    }
    
    public void Damage(Enemy enemy,Vector3 Point)
    {
        
        effect.transform.position=Point;
        effect.SetActive(true);
        enemy.Injure(damage);
    }
}
