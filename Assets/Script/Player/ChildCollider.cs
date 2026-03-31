using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class ChildCollider : MonoBehaviour
{
    public int AddForce=10;
    public AttackEffectCollider parentCollider;
    public Player player;
    public Soul soul;
    void Awake()
    {
        if(parentCollider==null)
        {
            parentCollider=transform.parent.GetComponent<AttackEffectCollider>();
        }
        soul=player.gameObject.GetComponent<PlayerInjure>().soul;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag=="Enemy")
        {
            Vector3 Point =gameObject.transform.position;
            Vector3 ClosestPoint=collision.ClosestPoint(Point);
            parentCollider.Damage(collision.gameObject.GetComponent<Enemy>(),ClosestPoint);
            //soul获取
            soul.soul+=10;
            if(this.gameObject.name=="Down")
            {
                player.rb.AddForce(new Vector2(0,AddForce));
            }
        }
    }
}
