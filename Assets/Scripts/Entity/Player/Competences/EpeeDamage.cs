using Unity.VisualScripting;
using UnityEngine;

public class EpeeDamage : MonoBehaviour
{
    private float damage;
    
    public void Init(float _damage)
    {
        damage = _damage;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyPrefab>().TakeDamage(damage);
        }
    }
}
