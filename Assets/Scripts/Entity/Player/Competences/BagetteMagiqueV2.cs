using UnityEngine;

public class BagetteMagiqueV2 : Arme
{
    [Header("Ray parameters")]
    public Cooldown rayTimer;
    public float rayDuration;
    private GameObject currentRay;
    public GameObject rayPrefabs;
    public float rayScale;

    [Header("Upgrade Stats")]
    public float rayScalePourcentage;
    public float damagePourcentage;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attSpeed = Controlleur.instance.damageFreq;
        timer.maxCooldownTime = attSpeed;
        timer.OnTimeout = OnTimeout;
        rayTimer.maxCooldownTime = rayDuration;
        rayTimer.OnTimeout = DestroyRay;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTimeout()
    {
        transform.localRotation = Quaternion.Euler(0, 0, Random.Range(0, 361));
        currentRay = Instantiate(rayPrefabs, transform.position, transform.rotation, transform);
    }

    void DestroyRay()
    {
        Destroy(currentRay);
        timer.Play();
    }

    public override void Amelioration()
    {
        
    }
}
