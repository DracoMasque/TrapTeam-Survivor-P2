using UnityEngine;

public class Laser : MonoBehaviour
{
    private float _damage;

    public void Init(float damage, float scale)
    {
        _damage = damage;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
           collision.gameObject.GetComponent<EnemyPrefab>().TakeDamage(_damage);
        }
    }
}
