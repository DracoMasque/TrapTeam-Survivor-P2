using UnityEngine;

public class LychsSkeleton : MonoBehaviour
{
    [SerializeField] private float speed = 5;
    [SerializeField] private float attaque = 5;
    [SerializeField] private float range = 2;
    Elements element;
    float nbAttaqueMax  = 3;
    int nbAttaqueRemaining = 1;
    [SerializeField] private Lych _lych;
    private DetectEnemy _detectEnemy;
    private GameObject _target;
    private EnemyPrefab enemyTarget;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        
    }
    
    public void Init(Elements elements, float nbAttaqueMult, GameObject lych, GameObject target)
    {
        element = elements;
        nbAttaqueMax *= nbAttaqueMult;
        nbAttaqueMax = Mathf.Ceil(nbAttaqueMax);
        nbAttaqueRemaining = Mathf.CeilToInt(nbAttaqueMax);
        _lych = lych.GetComponent<Lych>();
        _target = target;
        enemyTarget = _target.GetComponent<EnemyPrefab>();
        
        print("nbAttaqueMax " +  nbAttaqueMax);
    }

    // Update is called once per frame
    void Update()
    {
        if (GameManager.instance.paused) return;
        if (_target)
        {
            Walk();
            Attack();
        }
        
    }
    
    private void Walk()
    {
        transform.position = Vector2.MoveTowards(transform.position, _target.transform.position, 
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
        else if (nbAttaqueRemaining <= 0)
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
        if (Vector2.Distance(_target.transform.position, transform.position) <= range)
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
