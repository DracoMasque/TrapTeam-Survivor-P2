using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class DetectBoss : MonoBehaviour
{
    //[HideInInspector]
    public List<Boss> bosses;
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boss"))
        {
            bosses.Add(collision.GetComponent<Boss>());
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Boss"))
        {
            bosses.Remove(collision.GetComponent<Boss>());
        }
    }
}
