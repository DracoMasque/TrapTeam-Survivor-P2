using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

public class Magic : MonoBehaviour
{
    private float damage;
    private GameObject target;
    
    List<GameObject> targets = new List<GameObject>();

    private Cooldown timer;
    [SerializeField] private Animation dottedCircle;
    [SerializeField] private GameObject cooldownSprite;
    
    public void Init(GameObject _target, float _damage, float _magicCooldown)
    {
        target = _target;
        damage = _damage;
        
        timer = GetComponent<Cooldown>();
        timer.OnTimeout = DoThunder;
        
        if(timer) timer.maxCooldownTime = _magicCooldown;
        else print(timer);
        StartCooldown();
        dottedCircle.Play();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(target.tag))
        {
            targets.Add(other.gameObject);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag(target.tag))
        {
            targets.Remove(other.gameObject);
        }
    }
    void DoThunder()
    {
        if (target.CompareTag("Player") && targets.Count > 0)
        {
            bool negate = false;
            foreach (Equipement e in PlayerEquiment.instance.equipements)
            {
                if (e.GetComponent<AilesGorgone>() && e.GetComponent<AilesGorgone>().negateChance <= Random.Range(0, 101))
                {
                    e.EquipementAction();
                    negate = true;
                    break;
                }
            }
            if (!negate)
            {
                Controlleur.instance.currentHealth -=
                    Mathf.Round(damage * (1 - (Controlleur.instance.defense / 100)));
            }
        }
        else if (target.CompareTag("Enemy"))
        {
            foreach (var t in targets)
            {
                t.GetComponent<EnemyPrefab>().TakeDamage(damage);
            }
        }
        else if (target.CompareTag("Boss"))
        {
            target.GetComponent<Boss>().TakeDamage(damage, Elements.Maudit);
        }
        Destroy(gameObject);
    }

    Tween timerTween;
    void StartCooldown()
    {
        timer.Play();
        if (timerTween != null)
        {
            timerTween.Kill();
        }
        timerTween = cooldownSprite.transform.DOScale(new Vector3(0.2f,0.2f,0), timer.maxCooldownTime);
        timerTween.SetEase(Ease.Linear);
    }
}
