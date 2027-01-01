using System.Collections.Generic;
using UnityEngine;

public class Hydre : Boss
{
    private DetectEnemy _enemy;
    [SerializeField] private GameObject[] lasers;
    [SerializeField] private List<GameObject> laserTarget = new List<GameObject>();
    
    [HideInInspector] public List<GameObject> laserObject = new List<GameObject>();

    [SerializeField] private GameObject laserHolder;
    
    [SerializeField] GameObject laserPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        _enemy = GetComponent<DetectEnemy>();
        timer.OnTimeout = HydreAttack;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.paused)
        {
            return;
        }
        base.Update();
        laserTarget.RemoveAll(l => !l);
        if (laserTarget.Count < 3)
        {
            GetTarget();
        }

        if (laserTarget.Count > 0)
        {
            for (int i = 0; i < laserTarget.Count; i++)
            {
                Vector3 targetDir = lasers[i%2].transform.position - laserTarget[i].transform.position;
                float angle = Mathf.Atan2(targetDir.y, targetDir.x) * Mathf.Rad2Deg /*-180*/;
                lasers[i].transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }
    }
    
    protected override void Walk(Vector2 player_pos)
    {
        base.Walk(player_pos);

        if (transform.position.x - player_pos.x < 0)
        {
            laserHolder.transform.rotation = Quaternion.Euler(0, 180f, 0);
        }
        else
        {
            laserHolder.transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
    
    //print("HYDRE: lasers.Count : " + lasers.Length + " lasersTarget.Count : " + laserTarget.Count + " i : " + i);
    void GetTarget()
    {
        if (_enemy.enemies.Count > 0)
        {
            int indexLaser = 0;
            if (laserTarget.Count - 1 > 0)
            {
                indexLaser = laserTarget.Count - 1;
            }
            
            
            for (int i = indexLaser; i < lasers.Length; i++)
            {
                int index = Random.Range(0, _enemy.enemies.Count);
                laserTarget.Add(_enemy.enemies[index]);
            }
        }
    }

    void HydreAttack()
    {
        if (laserTarget.Count > 0)
        {
            animator.SetBool("Attack", true);
            foreach (GameObject l in lasers)
            {
                GameObject g = Instantiate(laserPrefab, l.transform.position, l.transform.rotation, l.transform);
                g.GetComponentInChildren<HydreLaser>().Init(gameObject, attack);
                laserObject.Add(g);
            }
        }
    }

    void HydreAttackFinished()
    {
        for (int i =0; i < laserObject.Count; i++)
        {
            print(i);
            Destroy(laserObject[i]);
        }
        laserTarget.Clear();
        laserObject.Clear();
        animator.SetBool("Attack", false);
    }
}
