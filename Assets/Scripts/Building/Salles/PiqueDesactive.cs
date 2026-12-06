
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PiqueDesactive : MonoBehaviour
{ 
    public  int degatPique = 5;
    public Room parentRoom = default;
    
    public Collider2D autreColision;
    public List<EnemyPrefab> enemies = new List<EnemyPrefab>();
    
    private Cooldown cooldown;
    private List<Animation> animations = new List<Animation>();
    private List<DegatPique> degatPiques = new List<DegatPique>();

    private bool isPlayerHere = false;
    bool activated = false;
    
    void Start()
    {
        cooldown = GetComponent<Cooldown>();
        cooldown.OnTimeout = ActivatePique;
        GetComponentsInChildren<Animation>(animations);
        GetComponentsInChildren<DegatPique>(degatPiques);
    }
    
    bool played = false; //timer.finished ne devrait pas être true dès le début. et ne devient jamais true si Play() n'est jamais appelé :(
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerHere = true;
            if (cooldown.finished || !played)
            {
                played = true;
                cooldown.Play();
                SpikesWarning();
            }
        }

        if (collision.CompareTag("Enemy"))
        {
            if (cooldown.finished || !played)
            {
                played = true;
                cooldown.Play();
                SpikesWarning();
            }
            enemies.Add(collision.gameObject.GetComponent<EnemyPrefab>());
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerHere = false;
        }
        if (collision.CompareTag("Enemy"))
        {
            enemies.Remove(collision.gameObject.GetComponent<EnemyPrefab>());
        }
        if (enemies.Count <= 0)
        {
            SpikesIdle();
        }
    }
    
    
    void ActivatePique()
    { 
        activated = !activated;
        if (activated)
        {
            cooldown.Play();
            SpikesAttack();
        }
        else
        {
            SpikesIdle();
        }
    }
    
    void SpikesWarning()
    {
        foreach (DegatPique d in degatPiques)
        {
            d.one();
        }
    }
    void SpikesIdle()
    {
        if (enemies.Count > 0)
        {
            SpikesWarning();
            return;
        }
        foreach (Animation animation in animations)
        {
            animation.CrossFadeQueued("Spikes_Idle");
        }
    }
    void SpikesAttack()
    {
        if (enemies.Count <= 0) return;
        foreach (EnemyPrefab enemy in enemies)
        {
            enemy.TakeDamageTrap(degatPique, parentRoom.elements.elements, parentRoom.bonusElement);
        }
        
        foreach (Animation animation in animations)
        {
            animation.Play("Spikes_Attack");
        }
    }
}