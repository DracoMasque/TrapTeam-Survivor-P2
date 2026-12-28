using UnityEngine;

public class BagetteMagiqueV2 : Arme
{
    public new Cooldown timer;
    [Header("Ray parameters")]
    public Cooldown rayTimer;
    public float rayDuration;
    private GameObject currentRay;
    public GameObject rayPrefabs;
    public float rayScale;

    [Header("Upgrade Stats")]
    public float rayScalePourcentage;
    public float damagePourcentage;
    public float durationPourcentage;
    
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
        currentRay.GetComponentInChildren<Laser>().Init(damage, rayScale);
        rayTimer.Play();
    }

    void DestroyRay()
    {
        Destroy(currentRay);
        timer.Play();
    }

    public override void Amelioration()
    {
        damage *= 1 + (damagePourcentage / 100f);
        rayDuration *= 1 + (durationPourcentage / 100f);
        rayTimer.maxCooldownTime = rayDuration;
        
        rayScale *= 1 + (rayScalePourcentage / 100f);
    }
    
    public override void copyArme(Arme arme, ArmeBullet armeBullet = null, Epee epee = null, BagetteMagiqueV2 bagetteMagique = null)
    {
        base.copyArme(arme);

        if (bagetteMagique)
        {
            rayScale = bagetteMagique.rayScale;
            rayDuration = bagetteMagique.rayDuration;
        }
    }
}
