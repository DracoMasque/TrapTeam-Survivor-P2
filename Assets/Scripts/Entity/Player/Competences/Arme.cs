using UnityEngine;
using UnityEngine.Serialization;

public abstract class Arme : MonoBehaviour
{
    public string name;
    [TextArea(5,20)] public string description;
    public Sprite image;
    public float damage = 10;
    public Rarity rarity;
    public TypeArme type;
    [HideInInspector] public float attSpeed;
    public ArmeAmelioration ameliorationCategorie;
    
    [SerializeField] protected Cooldown timer;
    
    public int armeID;

    public abstract void Amelioration();

    protected virtual void Start()
    {
        timer = GetComponent<Cooldown>();
        attSpeed = Controlleur.instance.damageFreq;
        timer.maxCooldownTime = attSpeed;
    }

    public virtual void CopyArme(Arme arme, ArmeBullet armeBullet = null, Epee epee = null, BagetteMagiqueV2 bagetteMagique = null)
    {
        damage = arme.damage;
        attSpeed = arme.attSpeed;
    }
    
    public virtual void ChangeSpeed(float playerAttackSpeed)
    {
        attSpeed = playerAttackSpeed;
        timer.maxCooldownTime = attSpeed;
    }
    
    
    
}
