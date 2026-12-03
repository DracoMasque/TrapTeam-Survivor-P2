using UnityEngine;

public class LychsSkeleton : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float attaque;
    [SerializeField] private float range;
    Elements element;
    float nbAttaqueMax;
    int nbAttaqueRemaining;
    private Lych _lych;
    private DetectEnemy _detectEnemy;
    private GameObject target;
    private EnemyPrefab enemyTarget;
    [SerializeField] private Animator animator;

    void Start()
    {
        _detectEnemy = GetComponent<DetectEnemy>();
        GetTarget();
    }

    void GetTarget()
    {
        target = _detectEnemy.enemies[0];

        for (int i = 0; i < _detectEnemy.enemies.Count; i++)
        {
            if (Vector2.Distance(_detectEnemy.enemies[i].transform.position, transform.position) <
                Vector2.Distance(target.transform.position, transform.position))
            {
                target = _detectEnemy.enemies[i];
            }
        }

        enemyTarget = target.GetComponent<EnemyPrefab>();
    }
    
    public void Init(Elements elements, float nbAttaqueMult, Lych lych)
    {
        element = elements;
        nbAttaqueMax *= nbAttaqueMult;
        nbAttaqueMax = Mathf.Ceil(nbAttaqueMax);
        nbAttaqueRemaining = Mathf.CeilToInt(nbAttaqueMax);
        _lych = lych;
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.paused) return;
        Walk();
        Attack();
    }
    
    private void Walk()
    {
        transform.position = Vector2.MoveTowards(transform.position, target.transform.position, 
            (speed) * Time.deltaTime);
        //spriteRenderer.flipX = (transform.position.x - player_pos.x > 0);
    }

    private void Attack()
    {
        if (nbAttaqueRemaining > 0 && IsClose())
        {
            animator.SetBool("Attack", true);
            enemyTarget.TakeDamageTrap(attaque, element, _lych.bonusElement);
            nbAttaqueRemaining--;
        }

        if (nbAttaqueRemaining <= 0)
        {
            Die();
        }
    }

    private void SkeletonAttackFinish()
    {
        animator.SetBool("Attack", false);
    }

    private bool IsClose()
    {
        if (Vector2.Distance(target.transform.position, transform.position) <= range)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void Die()
    {
        animator.SetBool("Dead", true);
    }

    private void SkeletonDieFinish()
    {
        _lych.skeletons.Remove(gameObject);
        Destroy(gameObject);
    }
}
