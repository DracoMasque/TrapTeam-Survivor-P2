using System.Collections.Generic;
using UnityEngine;

public class Lych : Boss
{
    [SerializeField] int maxSkeletons;
    [HideInInspector] public List<GameObject> skeletons =  new List<GameObject>();
    [SerializeField] private GameObject skeletonPrefab;
    [SerializeField] private float timeToSpawnSkeletons;
    
    private DetectEnemy _detectEnemy;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        timer.maxCooldownTime = timeToSpawnSkeletons;
        timer.OnTimeout = SpawnSkeletons;
        _detectEnemy = GetComponent<DetectEnemy>();
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
    }
    
    void SpawnSkeletons()
    {
        print("enemy in list " + _detectEnemy.enemies.Count);
        if (_detectEnemy.enemies.Count > 0 && skeletons.Count < maxSkeletons * bonusElement)
        {
            animator.SetBool("Summon", true);
        }
        else
        {
            timer.Play();
        }
    }

    Vector3 GetOffset()
    {
        Vector3 offset = new Vector3(1.5f, 1.5f, 1.5f);
        offset += transform.position;
        offset.y += Random.Range(-1f, 1f);
        offset.x += Random.Range(-1f, 1f);
        return offset;
    }

    private void SpawnSkeletonFinished()
    {
        animator.SetBool("Summon", false);
        GameObject skeleton = Instantiate(skeletonPrefab, GetOffset(), transform.rotation);
        skeletons.Add(skeleton);
        skeleton.GetComponent<LychsSkeleton>().Init(elementBoss.elements, bonusElement, gameObject, GetTarget());
        timer.Play();
    }
    
    GameObject GetTarget()
    {
        GameObject target = _detectEnemy.enemies[0];

        /*for (int i = 0; i < _detectEnemy.enemies.Count; i++)
        {
            if (Vector2.Distance(_detectEnemy.enemies[i].transform.position, transform.position) <
                Vector2.Distance(target.transform.position, transform.position))
            {
                target = _detectEnemy.enemies[i];
            }
        }*/

        target = _detectEnemy.enemies[Random.Range(0, _detectEnemy.enemies.Count)];

        return target;
    }
}
