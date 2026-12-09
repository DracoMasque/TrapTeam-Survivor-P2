using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Arrow : BasicBullet
{
    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }
    public virtual void Init(GameObject _target, float _damage, float _speed)
    {
        target = _target;
        damage = _damage;
        speed = _speed;
        
        direction = target.transform.position - transform.position;
        direction.Normalize();

        var targetRotation = Quaternion.LookRotation(Vector3.forward, direction);
        transform.rotation = targetRotation;

        Destroy(gameObject,10f);
    }
    public override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag(target.tag))
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                bool negate = false;
                foreach (Equipement e in PlayerEquiment.instance.equipements)
                {
                    if (e.GetComponent<AilesGorgone>() && e.GetComponent<AilesGorgone>().negateChance <= Random.Range(0, 101))
                    {
                        e.EquipementAction();
                        negate = true;
                        break;
                    }
                }
                if (!negate)
                {
                    collision.gameObject.GetComponent<Controlleur>().currentHealth -=
                                        Mathf.Round(damage * (1 - (Controlleur.instance.defense / 100)));
                } 
            } 
            else if (collision.gameObject.CompareTag("Enemy"))
            {
                collision.gameObject.GetComponent<EnemyPrefab>().TakeDamage(damage);
            }
            else if (collision.gameObject.CompareTag("Boss"))
            {
                collision.gameObject.GetComponent<Boss>().TakeDamage(damage, Elements.Nature);
            }
            
            Destroy(gameObject);
        }
    }
}
