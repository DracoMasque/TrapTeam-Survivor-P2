using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    [SerializeField] private WaveScriptable[] waves ;
    private WaveScriptable currentWave;
    private WaveScriptable nextWave;
    private Cooldown timer;
    public bool paused = false;
    public GameObject endGameScreen;
    public AudioSource musicFin;
    public AudioSource musicFond;
        
    [Range(1f, 100f)] public float etatsChance;
    [SerializeField] public Dictionary<Elements, GameObject> etats = new Dictionary<Elements, GameObject>()
    {
        { Elements.Feu, null },
        { Elements.Glace, null },
        { Elements.Nature, null },
        { Elements.Maudit, null },
    };
    
    private void Start()
    {
        timer = GetComponent<Cooldown>();
        timer.OnTimeout = EndGame;
        currentWave = waves[0];
        nextWave = waves[0];
        BroadcastMessage("ChangeEnemy", currentWave.enemies);
        
        instance = this;
        
    }
    
    void Update()
    {
        if (paused) return;
        
        if (timer.currentTime <= nextWave.time)
        {
            currentWave = nextWave;
            NextWave();
            if (currentWave.enemies.Count > 0)
            {
                // ReSharper disable once Unity.PerformanceCriticalCodeInvocation
                BroadcastMessage("ChangeEnemy", nextWave.enemies);
            }
        }
    }

    void EndGame()
    {
        endGameScreen.SetActive(true);
        paused = true;
        musicFond.Pause();
        musicFin.Play();
    }
    
    private void NextWave()
    {
        WaveScriptable newWave = currentWave;
        
        foreach (WaveScriptable wave in waves)
        {
            print(nextWave.time);
            if (wave.time < nextWave.time)
            {
                nextWave = wave;
                return;
            }
        }
        
    }
    
    public void GetEtats(EnemyPrefab enemy, Elements element)
    {
        if (etats.Count <= 0) return; //Je recevais le msg d'erreur "The Object you want to instantiate is null" jsp si ct normal mais dcp j'ai ajouté cette ligne
        if (etatsChance <= Random.Range(0f, 101f) && ElementManager.instance.elementLevels[element] > 1)
        {
            GameObject etatInstace = Instantiate(etats[element], enemy.transform);
            enemy.etat = etatInstace.GetComponent<Etat>();
            etatInstace.GetComponent<Etat>().StartEtat();
        }
    }
}
