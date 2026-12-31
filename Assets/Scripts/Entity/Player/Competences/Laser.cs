using UnityEngine;

public class Laser : MonoBehaviour
{
    private float _damage;

    public void Init(float damage, float scale)
    {
        _damage = damage;
        transform.localScale = new Vector3(scale, 1, 1);
        GetComponentInParent<SpriteRenderer>().size = new Vector2(scale, 2.8f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
           collision.gameObject.GetComponent<EnemyPrefab>().TakeDamage(_damage);
        }
    }
}
