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
    public float speed = 2;
    private Vector2 scale;

    [SerializeField] private Transform sword;

    void Start()
    {
        timer = GetComponent<Cooldown>();
        timer.OnTimeout = ArmeEpeeAttack;
        scale = transform.localScale;
        sword.GetComponent<EpeeDamage>().Init(damage);
        sword.gameObject.SetActive(false);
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
    
    void ArmeEpeeAttack()
    {
        if (enemies.Count == 0) return;
        //Get closest enemy change sword angle accordingly
        GameObject closestEnemy = enemies[0].gameObject;
        foreach (EnemyPrefab enemy in enemies)
        {
            var curEnemyDist = closestEnemy.transform.position - transform.position;
            var newEnemyDist = enemy.transform.position - transform.position;
            if (curEnemyDist.magnitude > newEnemyDist.magnitude)
            {
                closestEnemy = enemy.gameObject;
            }
        }
        UpdateRotation(closestEnemy.transform.position);
    }
    
    private Tween rotationTween;
    private void UpdateRotation(Vector3 point1)
    {
        sword.gameObject.SetActive(true);
        var angleZ =  Math.Atan2(sword.position.y - point1.y, sword.position.x - point1.x);
        var angle = new Vector3(0, 0, Mathf.Rad2Deg *(float)angleZ + 180f + 45f);
        
        if (rotationTween != null)
        {
            rotationTween.Kill();
        }
        sword.eulerAngles = new Vector3(0, 0, angle.z - 90f);
        rotationTween = sword.DORotate(angle, 1f/speed);
        rotationTween.onComplete += () =>
        {
            rotationTween.Kill();
            sword.gameObject.SetActive(false);
        };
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
