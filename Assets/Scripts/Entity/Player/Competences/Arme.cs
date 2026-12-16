using UnityEngine;

public abstract class Arme : MonoBehaviour
{
    public string name;
    [TextArea(5,20)] public string description;
    public Sprite image;
    public float damage = 10;
    public Rarity rarity;
    public TypeArme type;
    public float baseSpeed = 2;
    protected float speed;
    
    protected Cooldown timer;
    
    public int armeID;

    public abstract void Amelioration();

    void Start()
    {
        speed = baseSpeed;
    }
    
    public void ChangeSpeed(float playerAttackSpeed)
    {
        speed -= baseSpeed * playerAttackSpeed;
        timer.maxCooldownTime = baseSpeed;
    }
    
}
