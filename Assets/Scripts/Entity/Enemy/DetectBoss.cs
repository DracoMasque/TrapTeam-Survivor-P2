using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class DetectBoss : MonoBehaviour
{
    //[HideInInspector]
    public List<GameObject> bosses;
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boss"))
        {
            bosses.Add(collision.gameObject);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boss"))
        {
            bosses.Remove(collision.gameObject);
        }
    }
}
