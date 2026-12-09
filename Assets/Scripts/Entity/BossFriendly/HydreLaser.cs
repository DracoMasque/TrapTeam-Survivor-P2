using System;
using System.Collections.Generic;
using UnityEngine;

public class HydreLaser : MonoBehaviour
{
    private Cooldown damageInterval;
    private List<EnemyPrefab> enemies = new List<EnemyPrefab>();
    
    Hydre _hydre;
    float _damage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        damageInterval = GetComponent<Cooldown>();
        damageInterval.OnTimeout = DoDamage;
    }

    public void Init(GameObject hydre, float damage)
    {
        _hydre = hydre.GetComponent<Hydre>();
        _damage = damage;
    }

    void DoDamage()
    {
        if (enemies.Count > 0)
        {
            foreach (EnemyPrefab e in enemies)
            {
                e.TakeDamageTrap(_damage, _hydre.elementBoss.elements, _hydre.bonusElement);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && !enemies.Contains(other.GetComponent<EnemyPrefab>()))
        {
            enemies.Add(other.GetComponent<EnemyPrefab>());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemies.Remove(other.GetComponent<EnemyPrefab>());
        }
    }
}
