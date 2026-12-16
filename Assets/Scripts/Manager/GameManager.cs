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
        
    [Range(1f, 100f)] public float etatsChance;
    private Dictionary<Elements, GameObject> etats = new Dictionary<Elements, GameObject>()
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
                print("Broadcast");
                BroadcastMessage("ChangeEnemy", nextWave.enemies);
            }
        }
    }

    void EndGame()
    {
        endGameScreen.SetActive(true);
        paused = true;
    }
    
    private void NextWave()
    {
        WaveScriptable newWave = currentWave;
        newWave.time = timer.maxCooldownTime;
        
        foreach (WaveScriptable wave in waves)
        {
            
            if (wave.time < nextWave.time)
            {
                nextWave = wave;
                print(wave.time + " >= " + nextWave.time);
                print("change to wave " + wave);
                return;
            }
        }
        
    }
    
    public void GetEtats(EnemyPrefab enemy, Elements element)
    {
        if (etatsChance <= Random.Range(0f, 101f) && ElementManager.instance.elementLevels[element] > 0)
        {
            GameObject etatInstace = Instantiate(etats[element], enemy.transform, true);
            enemy.etat = etatInstace.GetComponent<Etat>();
            etatInstace.GetComponent<Etat>().StartEtat();
        }
    }
}
