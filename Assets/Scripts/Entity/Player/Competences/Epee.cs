using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Epee : Arme
{
    private List<EnemyPrefab> enemies = new List<EnemyPrefab>();
    private Cooldown timer;
    public int pourcentageDamage = 10;
    public int pourcentageScaleB = 10;
    private Vector2 scale;


    private Quaternion rotation;
    
    void Start()
    {
        timer = GetComponent<Cooldown>();
        timer.OnTimeout = ArmeAuraAttack;
        scale = transform.localScale;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemies.Add(other.gameObject.GetComponent<EnemyPrefab>());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemies.Remove(other.gameObject.GetComponent<EnemyPrefab>());
        }
    }
    void ArmeAuraAttack()
    {
        if (enemies.Count == 0) return;
        //Get closest enemy and their angle to the player
        foreach (EnemyPrefab enemy in enemies)
        {
            var angle = Vector3.Angle(transform.position, enemy.transform.position); 
            // get a max
            print("angle : " + angle + " rotation : " + rotation + " current rotation : " + transform.rotation.eulerAngles);
            
            transform.rotation *= rotation;
            
            enemy.TakeDamage(damage);
        }
    }
    private Tween fadeTweenFire;

    private void UpdateRotation()
    {

    }
    public override void Amelioration()
    {
        Debug.Log("ArmeAura");
        damage += damage * pourcentageDamage / 100 ;
        float pourcentageScale = 1f + (pourcentageScaleB / 100f);
        Vector2 newScale = transform.localScale * pourcentageScale;
        transform.localScale = newScale;
    }
    
}
