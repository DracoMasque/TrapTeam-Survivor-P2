using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public class Epee : Arme
{
    private List<EnemyPrefab> enemies = new List<EnemyPrefab>();
    [FormerlySerializedAs("speed")] public float swordSpeed = 0.7f;
    public int pourcentageDamage = 10;
    public int pourcentageScaleB = 10;
    private Vector2 scale;
    public GameObject hitbox;

    private BoxCollider2D col;
    private SpriteRenderer sr;
    
    [SerializeField] private Transform swordRotationAnchor;
    public SpriteRenderer circle;
    public Vector2 circleSize;
    public CircleCollider2D circleCollider;
    public float circleColliderSize;

    public Vector2 swordScale;
    public Vector3 hitboxScale;

    protected override void Start()
    {
        base.Start();
        timer.OnTimeout = ArmeEpeeAttack;
        scale = transform.localScale;
        swordRotationAnchor.GetComponentInChildren<EpeeDamage>().Init(damage);
        swordRotationAnchor.gameObject.SetActive(false);

        col = swordRotationAnchor.GetComponentInChildren<BoxCollider2D>();
        sr =  swordRotationAnchor.GetComponentInChildren<SpriteRenderer>();
        circle = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();
        
        swordScale = new Vector2(sr.size.x, 2.8f);
        hitboxScale = hitbox.transform.localScale;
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
        swordRotationAnchor.gameObject.SetActive(true);
        var angleZ =  Math.Atan2(swordRotationAnchor.position.y - point1.y, swordRotationAnchor.position.x - point1.x);
        var angle = new Vector3(0, 0, Mathf.Rad2Deg *(float)angleZ + 180f + 45f);
        
        if (rotationTween != null)
        {
            rotationTween.Kill();
        }
        swordRotationAnchor.eulerAngles = new Vector3(0, 0, angle.z - 90f);
        rotationTween = swordRotationAnchor.DORotate(angle, 1f/swordSpeed);
        rotationTween.onComplete += () =>
        {
            rotationTween.Kill();
            swordRotationAnchor.gameObject.SetActive(false);
        };
        /*swordRotationAnchor.gameObject.SetActive(true);
        var angleZ =  Math.Atan2(swordRotationAnchor.position.y - point1.y, swordRotationAnchor.position.x - point1.x);
        var angle = new Vector3(0, 0, Mathf.Rad2Deg *(float)angleZ + 180f + 45f);
        
        if (rotationTween != null)
        {
            rotationTween.Kill();
        }
        //swordRotationAnchor.eulerAngles = new Vector3(0, 0, angle.z - 90f);
        rotationTween = swordRotationAnchor.DORotate(angle, 1f/attSpeed);
        print(1f/attSpeed);
        rotationTween.onComplete += () =>
        {
            print("hello???");
            swordRotationAnchor.gameObject.SetActive(false);
        };*/
    }
    
    public override void Amelioration()
    {
        damage += damage * pourcentageDamage / 100 ;
        damage = Mathf.Ceil(damage);
        swordRotationAnchor.GetComponentInChildren<EpeeDamage>().Init(damage);
        float pourcentageScale = 1f + (pourcentageScaleB / 100f);

        float newSpriteSizeX = sr.size.x * pourcentageScale;
        /*float newColSizeX = col.size.x + (sr.size.x * (pourcentageScaleB / 100f)) /*col.size.x * pourcentageScale#1#;
        float newColOffsetX = col.offset.x + (sr.size.x * (pourcentageScaleB / 100f)) /*col.offset.x * pourcentageScale#1#/*1.76f + (1.76f - newColSizeX)/2f#1#;*/
        
        var incr = sr.size*pourcentageScale - sr.size ;
        swordScale = new Vector2(newSpriteSizeX, 2.8f);
        sr.size = swordScale;
        /*col.size = new Vector2(newColSizeX, 0.67f);
        col.offset = new Vector2(newColOffsetX, 0);*/
        hitboxScale = new Vector3(newSpriteSizeX + (sr.size.x * (pourcentageScaleB / 100f)), 1, 1);
        hitbox.transform.localScale = hitboxScale;

        circleSize = circle.size + (incr * 2);
        circle.size = circleSize;
        circleColliderSize = circleCollider.radius + incr.x;
        circleCollider.radius = circleColliderSize;
        
        //Vector2 newScale = transform.localScale * pourcentageScale;
        //transform.localScale = newScale;
    }
    
    //Pour augmenter l'image
    //minimum size.x = 2.8
    //maximum size = 
    //size.x = new_size
    
    //Pour augmenter le collider
    
    //minimum size.x = 1.76
    //maximum size.x = 17.6
    //size.x -> new_size
    //offset.x -> 1.76 + (1.76 - size.x)/2

    public override void CopyArme(Arme arme, ArmeBullet armeBullet = null, Epee epee = null, BagetteMagiqueV2 bagetteMagique = null)
    {
        base.CopyArme(arme, armeBullet, epee, bagetteMagique);
        if (epee)
        {
            swordScale = epee.swordScale;
            swordScale = epee.sr.size; 
            hitboxScale = epee.hitboxScale;
            hitbox.transform.localScale = hitboxScale;
            damage = epee.damage;
            circleColliderSize = epee.circleColliderSize;
            circleCollider.radius = circleColliderSize;
            circleSize = epee.circleSize;
            circle.size = circleSize;
        }
    }
}
