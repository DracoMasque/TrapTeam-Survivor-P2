using UnityEngine;

public class Material : MonoBehaviour
{
    public int value;
    
        void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerBuilding player = collision.gameObject.GetComponent<PlayerBuilding>();
            player.numberMaterial += value;
            /*if (player.numberMaterial >= player.requiredMaterial)
            {
                player.numberMaterial = player.requiredMaterial;
            }*/
            Destroy(gameObject);
        }
    }
}
