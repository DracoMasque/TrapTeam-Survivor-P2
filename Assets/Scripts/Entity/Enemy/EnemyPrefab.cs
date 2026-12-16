using System.Collections.Generic;
using UnityEngine;

public class EnemyPrefab : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] int maxHealth = 10;
    public float currentHealth;
    [SerializeField] protected int attack = 10;
    
    public float speed;
    [HideInInspector] public float modSpeedTrap = 0;
    
    public float damage;
    [HideInInspector] public float damageUpgrade = 0;
    [HideInInspector] public float modDamage = 0;
    
    [Tooltip("in seconds")] public float damageFreq;
    [HideInInspector] public float damageFreqUpgrade = 0;
    [HideInInspector] public float modDamageFreq = 1;

    public float defense;
    [HideInInspector] public float defenseUpgrade = 0;
    [HideInInspector] public float modDefense = 0;

    [SerializeField] protected float range;
    [HideInInspector] public float rangeUpgrade;
    [HideInInspector] public float modRange = 0;
    
    public int xpToDrop = 1;
    
    [Header("Prefabs")] 
    private RandomDrop _randomDrop;
    [SerializeField] GameObject xpPrefab;
    [SerializeField] protected ElementWeakScriptable elements;
    public Etat etat;
    [HideInInspector] public GameObject closestEnemy;
    protected DetectEnemy detectEnemy;
    protected DetectBoss detectBoss;
    
    protected GameObject player;
    protected Controlleur playerControlleur;
    
    protected Cooldown timer;
    
    protected Animator animator;
    protected Animation animationComponent;

    protected Rigidbody2D rb;
    
    protected GameManager gameManager;
    protected SpriteRenderer spriteRenderer;
   
    public virtual void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = 10;
        currentHealth = maxHealth;
        player = Controlleur.instance.gameObject;
        playerControlleur = Controlleur.instance;
        timer = GetComponent<Cooldown>();
        animator = GetComponent<Animator>();
        animationComponent = GetComponent<Animation>();
        gameManager = GameManager.instance;
        _randomDrop = GetComponent<RandomDrop>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        detectEnemy = GetComponent<DetectEnemy>();
        detectBoss = GetComponent<DetectBoss>();
    }
    
    
    //====================WALKING====================//
    void Update()
    {
        if (gameManager.paused)
        {
            return;
        }

        if (etat != null && etat.GetComponent<Confusion>())
        {
            Walk(closestEnemy.transform.position);
        }
        else
        {
            Walk(player.transform.position);
        }
        Attack();
    }
    public virtual void Walk(Vector2 player_pos)
    {
        transform.position = Vector2.MoveTowards(
            transform.position, 
            player_pos, 
            (speed) * Time.deltaTime
            );
        spriteRenderer.flipX = (transform.position.x - player_pos.x > 0);

    }

    
    //====================ATTACK====================//
    
    //Comment l'enemy attaque le joueur
    public virtual void Attack()
    {
        bool negate = false;
        if (timer.finished && IsClose())
        {
            animator.SetBool("Attacking", true);
            if (etat != null && etat.GetComponent<Confusion>())
            {
                print("Prefab attacking enemy");
                closestEnemy.GetComponent<EnemyPrefab>().TakeDamage(damage);
                //currentHealth -= Mathf.Ceil((attack * (1 + (damage / 100))) * (1 - (Controlleur.instance.defense / 100)));
            }
            else
            {
                GameObject closestBoss = GetClosestBoss();
                if (closestBoss != null && Vector2.Distance(transform.position, closestBoss.transform.position) < 
                    Vector2.Distance(transform.position, player.transform.position))
                {
                    
                    closestBoss.GetComponent<Boss>().TakeDamage((attack * (1 + (damage / 100))), elements.elements);
                }
                else
                {
                  foreach (Equipement e in PlayerEquiment.instance.equipements)
                  {
                      if (e.GetComponent<AilesGorgone>() && e.GetComponent<AilesGorgone>().negateChance <= Random.Range(0, 101))
                      {
                          e.EquipementAction();
                          negate = true;
                          break;
                      }
                  }
                  if (!negate)
                  {
                      playerControlleur.currentHealth -=
                          Mathf.Round((attack * (1 + (damage / 100))) * (1 - (Controlleur.instance.defense / 100)));
                  }  
                }
                 
            }
            
            timer.Play();
        }
    }
    //Quand l'animation d'attaque est terminé, reviens a l'anim de déplacement de l'animator
    private void AttackFinished()
    {
        animator.SetBool("Attacking", false);
    }
    //Est ce que le joueur est dans le range de l'enemy
    protected bool IsClose()
    {
        bool result = false;
        if (etat != null && etat.GetComponent<Confusion>())
        {
            if (Vector2.Distance(transform.position, closestEnemy.transform.position) <= range)
            {
                result = true;
            }
        }
        else
        {
            if (Vector2.Distance(transform.position, player.transform.position) <= range ||
                (detectBoss.bosses.Count > 0 && Vector2.Distance(transform.position, GetClosestBoss().transform.position) <= range))
            {
                result = true;
            }
        }
        return result;
    }
    
    protected GameObject GetClosestBoss()
    {
        GameObject closest = null;
        if (detectBoss.bosses.Count > 0)
        {
            closest = detectBoss.bosses[0];
            for (int i = 1; i < detectBoss.bosses.Count; i++)
            {
                if (Vector2.Distance(transform.position, detectBoss.bosses[i].transform.position) <
                    Vector2.Distance(transform.position, closest.transform.position))
                {
                    closest = detectBoss.bosses[i];
                }
            }
        }

        return closest;
    }
    
    //====================DEATH====================//
    
    public void TakeDamage(float damage)
    {
        float damageToTake;
        if (ElementManager.instance.elementDominant == elements.weakness)
        {
            damageToTake = Mathf.Ceil(((damage * (1 + (playerControlleur.damage / 100))) +
                                         (ElementManager.instance.elementBonusTotal[
                                              ElementManager.instance.elementDominant] *
                                          1.50f)) * (1 - (defense / 100)));
        }
        else if (ElementManager.instance.elementDominant == elements.strength)
        {
            damageToTake = Mathf.Ceil(((damage * (1 + (playerControlleur.damage / 100))) +
                                       (ElementManager.instance.elementBonusTotal[
                                            ElementManager.instance.elementDominant] *
                                        0.50f)) * (1 - (defense / 100)));
        }
        else
        {
            damageToTake = Mathf.Ceil(((damage * (1 + (playerControlleur.damage / 100))) +
                                       (ElementManager.instance.elementBonusTotal[
                                           ElementManager.instance.elementDominant]))
                                      * (1 - (defense / 100)));
        }

        if (Random.Range(0, 101) < playerControlleur.critChance)
        {
            currentHealth -= damageToTake * (1 + (playerControlleur.critDamage / 100));
        }
        else
        {
            currentHealth -= damageToTake;
        }
        foreach(Equipement e in PlayerEquiment.instance.equipements)
        {
            if (e.GetComponent<Vampirism>())
            {
                e.GetComponent<Vampirism>().VampHeal(damageToTake);
            }
        }

        if (!etat && ElementManager.instance.elementDominant != Elements.None)
        {
            GameManager.instance.GetEtats(this, ElementManager.instance.elementDominant);
        }

        if (etat && etat.GetComponent<Maudit>())
        {
            if (etat.GetComponent<Maudit>().propagationChance <= Random.Range(0, 101))
            {
                List<GameObject> closestEnemies = detectEnemy.enemies;
                GameObject closest = closestEnemies[0];
                for (int i = 1; i < closestEnemies.Count; i++)
                {
                    if (Vector2.Distance(closestEnemies[i].transform.position, transform.position) <
                        Vector2.Distance(closest.transform.position, transform.position))
                    {
                        closest = closestEnemies[i];
                    }
                }

                List<GameObject> alreadyTouched = new List<GameObject>();
                alreadyTouched.Add(gameObject);
                closest.GetComponent<EnemyPrefab>().TakeDamagePropagation(etat.GetComponent<Maudit>().propagationRange, 
                    Mathf.Ceil((damage * (1 + (playerControlleur.damage / 100))) / 2), etat.GetComponent<Maudit>().propagationChance, alreadyTouched);
            }
        }
        
        if (currentHealth <= 0)
        {
            print("die from attack damage");
            Die();
        }
    }
    
    public void TakeDamageTrap(float damage, Elements element, float trapBonus)
        {
            if (element == elements.weakness)
            {
                currentHealth -= Mathf.Ceil((damage * trapBonus * 1.50f) * (1 - (defense / 100)));
            }
            else if (element == elements.strength)
            {
                currentHealth -= Mathf.Ceil((damage * trapBonus * 0.50f) * (1 - (defense / 100)));
            }
            else
            {
                currentHealth -= Mathf.Ceil((damage * trapBonus) * (1 - (defense / 100)));
            }
            
            if (etat == null)
            {
                GameManager.instance.GetEtats(this, element);
            }
            
            if (currentHealth <= 0)
            {
                print("die from trap damage");
                Die();
            }
        }

    public void TakeDamagePropagation(float propagationRange ,float damage, float propagationChance, List<GameObject> alreadyTouched)
    {
        
        currentHealth -= Mathf.Ceil(damage * (1 - (defense / 100)));
        
        if (propagationChance <= Random.Range(0, 101))
        {
            List<GameObject> closestEnemies = detectEnemy.enemies;
            GameObject closest = closestEnemies[0];
            for (int i = 1; i < closestEnemies.Count; i++)
            {
                if (Vector2.Distance(closestEnemies[i].transform.position, transform.position) < propagationRange &&
                    closestEnemies[i] != alreadyTouched[^1] &&
                    Vector2.Distance(closestEnemies[i].transform.position, transform.position) <
                    Vector2.Distance(closest.transform.position, transform.position))
                {
                    closest = closestEnemies[i];
                }
            }

            alreadyTouched.Add(gameObject);
            closest.GetComponent<EnemyPrefab>().TakeDamagePropagation(propagationRange, Mathf.Ceil(damage / 2), propagationChance, alreadyTouched);
        }
        
        if (currentHealth <= 0)
        {
            print("die from propagation damage");
            Die();
        }
    }
    
    private void Die()
    {
        print("dead enemy");
        animator.SetBool("Dead", true);
    }
    
    private void DieFinished()
    {
        GameObject drop = _randomDrop.GetRandomDrop();
        if (drop.GetComponent<XP>() != null)
        {
            drop.GetComponent<XP>().valueXp = xpToDrop;
        }
        else
        {
            xpPrefab.GetComponent<XP>().valueXp = xpToDrop;
            Instantiate(xpPrefab, transform.position, transform.rotation);
        }
        Instantiate(drop, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    public void Heal(float heal)
    {
        currentHealth += heal;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
    }
    //====================STATS====================//
    public void RedoSpeedModTrap(float modTrap)
    {
        modSpeedTrap += modTrap; 
        speed += Mathf.Ceil(modSpeedTrap);
    }

    public void SpeedReturn(float modTrap)
    {
        speed += Mathf.Abs(modTrap);
    }
    
    public void RedoDamageModTrap(float modTrap)
    {
        modDamage += modTrap; 
        damage += Mathf.Ceil(modDamage);
    }

    public void DamageReturn(float modTrap)
    {
        damage += Mathf.Abs(modTrap);
    }
}
