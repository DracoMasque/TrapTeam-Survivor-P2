using Unity.VisualScripting;
using UnityEngine;

public class EpeeDamage : MonoBehaviour
{
    public delegate void FiringDelegate();
    public FiringDelegate Attack;
    private float damage;
    
    public void Init(float _damage)
    {
        damage = _damage;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            print("take damage : " + damage);
            other.GetComponent<EnemyPrefab>().TakeDamage(damage);
        }
    }
}
