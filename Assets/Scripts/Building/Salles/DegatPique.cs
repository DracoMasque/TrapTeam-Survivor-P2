using System;
using System.Collections.Generic;
using UnityEngine;

public class DegatPique : MonoBehaviour
{
    public  int degatPique;
    public Sprite[] sprites;
    public Room parentRoom;
    public bool individualSpikes = true;
    
    [HideInInspector] public List<EnemyPrefab> enemies = new List<EnemyPrefab>();
    
    private SpriteRenderer selfSprite;
    public delegate void FiringDelegate();
    public FiringDelegate OnHurt;

    public AudioSource sdPique;
    
    void Start()
    {
        selfSprite = gameObject.GetComponent<SpriteRenderer>();
        if (!individualSpikes)
        {
            GetComponent<Collider2D>().enabled = false;
        }
        else OnHurt = Hurt;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // if (collision.gameObject.tag == "Player")
        // {
        //     collision.gameObject.GetComponent<Controlleur>().currentHealth -= degatPique;
        //     
        // }

        if (collision.gameObject.tag == "Enemy")
        {
            enemies.Add(collision.gameObject.GetComponent<EnemyPrefab>());
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            enemies.Remove(collision.gameObject.GetComponent<EnemyPrefab>());
        }
    }
    
    public void HurtAnim()
    {
        OnHurt();
    }

    private void Hurt()
    {
        if (enemies.Count <= 0) return;
        foreach (EnemyPrefab enemy in enemies)
        {
            enemy.TakeDamageTrap(degatPique, parentRoom.elements.elements, parentRoom.bonusElement);
        }
    }

    void zero()
    {
        selfSprite.sprite = sprites[4];
    }
    public void one()
    {
        selfSprite.sprite = sprites[0];
        sdPique.Play();
    }
    void two()
    {
        selfSprite.sprite = sprites[1];
    }
    void three()
    {
        selfSprite.sprite = sprites[2];
    }
    void four()
    {
        Hurt();
        selfSprite.sprite = sprites[3];
    }
}
