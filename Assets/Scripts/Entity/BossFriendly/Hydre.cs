using System.Collections.Generic;
using UnityEngine;

public class Hydre : Boss
{
    private DetectEnemy _enemy;
    [SerializeField] private GameObject[] lasers;
    private List<GameObject> laserTarget = new List<GameObject>();
    
    [SerializeField] GameObject laserPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        _enemy = GetComponent<DetectEnemy>();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
        
        if (laserTarget.Count <= 0)
        {
            GetTarget();
        }

        for (int i = 0; i < laserTarget.Count; i++)
        {
            lasers[i].transform.LookAt(laserTarget[i].transform.position);
        }
    }

    void GetTarget()
    {
        if (_enemy.enemies.Count > 0)
        {
            for (int i = 0; i < lasers.Length; i++)
            {
                laserTarget.Add(_enemy.enemies[Random.Range(0, _enemy.enemies.Count + 1)]);
            }
        }
    }

    void HydreAttack()
    {
        foreach (GameObject l in lasers)
        {
            GameObject g = Instantiate(laserPrefab, l.transform.position, l.transform.rotation, l.transform);
            g.GetComponent<HydreLaser>().Init(gameObject, attack);
        }
    }

    void HydreAttackFinished()
    {
        foreach (GameObject l in lasers)
        {
            Destroy(l.transform.GetChild(1));
        }
        laserTarget.Clear();
    }
}
