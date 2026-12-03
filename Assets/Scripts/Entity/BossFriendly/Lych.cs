using System.Collections.Generic;
using UnityEngine;

public class Lych : Boss
{
    [SerializeField] int maxSkeletons;
    [HideInInspector] public List<GameObject> skeletons;
    [SerializeField] private GameObject skeletonPrefab;
    [SerializeField] private float timeToSpawnSkeletons;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        base.Start();
        timer.maxCooldownTime = timeToSpawnSkeletons;
        timer.OnTimeout = SpawnSkeletons;
    }

    // Update is called once per frame
    void Update()
    {
        base.Update();
    }
    
    void SpawnSkeletons()
    {
        if (skeletons.Count > 0)
        {
            animator.SetBool("Summon", true);
        }
    }

    Vector3 GetOffset()
    {
        Vector3 offset = new Vector3(0.2f, 0.2f, 0.2f);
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
        skeleton.GetComponent<LychsSkeleton>().Init(elementBoss.elements, bonusElement, this);
        timer.Play();
    }
}
