using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ArmeBullet : Arme
{
    [SerializeField] GameObject bulletPrefab;
    private DetectEnemy detectEnemy;
    private GameObject player;
    
    List<GameObject> enemies;
    [HideInInspector]
    public GameObject target;
    public float bulletSpeed;
    public float pourcentageDamage = 10;
    public float pourcentageSpeed = 10;
    public float modAttSpeed;

    protected override void Start()
    { 
        base.Start();
        player = GameObject.FindGameObjectWithTag("Player");
        timer.OnTimeout = OnTimeout;
        detectEnemy = GetComponent<DetectEnemy>();
        enemies = detectEnemy.enemies;
    }

    void OnTimeout()
    {        if (timer.finished && detectEnemy.enemies.Count > 0)
        {
            LaunchBullet();
            timer.Play();
        }
        
    }
    // ReSharper disable Unity.PerformanceAnalysis
    void LaunchBullet()
    {
        target = TargetEnemy();
        var bullet = Instantiate(bulletPrefab, transform.position, transform.rotation);
        bullet.GetComponent<BasicBullet>().Init(target, damage, bulletSpeed);
    }

    GameObject TargetEnemy()
    {
        //Get the player
        //Get every body that have the tag monster in collision shape Collider2D.GetShapes(PhysicsSahpeType2D.Circle)
        //Calculate all of their distance to the player
        //Sort them and take the smallest one
        SortedDictionary<float,GameObject> distanceList = new SortedDictionary<float, GameObject>();
        foreach (var enemy in enemies)
        {
            float distance = Vector2.Distance(enemy.transform.position, player.transform.position);
            distanceList.Add(distance, enemy.gameObject);
        }
        GameObject result = distanceList.ElementAt(0).Value;
        return result;
    }

    public override void Amelioration()
    {
        print("before : "+damage);
        damage *= 1 + (pourcentageDamage / 100);
        print("after : "+damage);
        modAttSpeed += Controlleur.instance.baseDamageFreq * (pourcentageSpeed/100);
        ChangeSpeed(Controlleur.instance.damageFreq);
    }

    public override void ChangeSpeed(float playerAttackSpeed)
    {
        base.ChangeSpeed(playerAttackSpeed);
        RedoAttSpeed();
    }

    private void RedoAttSpeed()
    {
        attSpeed -= modAttSpeed;
        timer.maxCooldownTime = attSpeed;
    }

    public override void CopyArme(Arme arme, ArmeBullet armeBullet = null, Epee epee = null, BagetteMagiqueV2 bagetteMagique = null)
    {
        base.CopyArme(arme);
        
        if (armeBullet)
        {
            modAttSpeed = armeBullet.modAttSpeed;
            RedoAttSpeed();
        }
    }
}
