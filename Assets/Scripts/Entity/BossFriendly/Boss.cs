using UnityEngine;

public abstract class Boss : MonoBehaviour
{
    [SerializeField] protected Cooldown timer;
    [Header("Stats")]
    [SerializeField] float maxHealth = 10;
    public float currentHealth;
    public int attack;
    public ElementWeakScriptable elementBoss;
    public float speed;
    public float distanceToPlayer;
    [HideInInspector] public float bonusElement;
    
    protected bool isAlive => currentHealth > 0;
    protected Vector2 respawnPos;
    
    private SpriteRenderer spriteRenderer;
    protected GameObject player;
    protected Room bossRoom;
    
    private Rigidbody2D rb;
    
    protected Animator animator;

    public virtual void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = Controlleur.instance.gameObject;
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
        bossRoom = GetComponentInParent<Room>();
        bonusElement = bossRoom.bonusElement;
        elementBoss = bossRoom.elements;
        respawnPos = transform.position;
    }

    public virtual void Update()
    {
        if (GameManager.instance.paused)
        {
            return;
        }
        
        Walk(player.transform.position);
        if (!isAlive)
        {
            BossDie();
        }
    }
    
    private void Walk(Vector2 player_pos)
    {
        if (Vector2.Distance(player_pos, transform.position) >= distanceToPlayer)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                player_pos,
                (speed) * Time.deltaTime
            );
        }
        else
        {
            
        }

        if (transform.position.x - player_pos.x > 0)
        {
            transform.Rotate(0f, 180f, 0f);
        }
        else
        {
            transform.Rotate(0f, 0f, 0f);
        }
    }
    
    private void AttackFinished()
    {
        animator.SetBool("Attacking", false);
    }

    public void TakeDamage(float damage, Elements element)
    {
        if (element == elementBoss.weakness)
        {
            currentHealth -= Mathf.Ceil(damage * 1.50f);
        }
        else if (element == elementBoss.strength)
        {
            currentHealth -= Mathf.Ceil(damage * 0.50f);
        }
        else
        {
            currentHealth -= Mathf.Ceil(damage);
        }

        if (currentHealth <= 0)
        {
            BossDie();
        }
    }
    
    private void BossDie()
    {
        animator.SetBool("Dead", true);
    }

    private void BossDieFinished()
    {
        gameObject.SetActive(false);
        transform.position = respawnPos;
        SendMessageUpwards("BossDied");
    }
    
    public void Revive()
    {
        currentHealth = maxHealth * bossRoom.bonusElement;
        gameObject.SetActive(true);
    }
    
}
