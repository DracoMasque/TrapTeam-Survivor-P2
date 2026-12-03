using System;
using UnityEngine;

public class Cooldown : MonoBehaviour
{
    private GameManager gameManager;
    
    [SerializeField] private bool autoStart = true;
    public bool _canStart = false;
    [SerializeField] public bool loop = true;
    [SerializeField] public float maxCooldownTime = 2f;
    [HideInInspector] public bool finished = true;
    //[HideInInspector]
    public float currentTime = 0f;
    
    [HideInInspector] public delegate void FiringDelegate();
    public FiringDelegate OnTimeout;
    
    private void Start()
    {
        currentTime = maxCooldownTime;
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        _canStart = autoStart;
        finished = true;
    }

    public void Play()
    {
        _canStart = true;
        finished = false;
        currentTime = maxCooldownTime;
    }

    private void Update()
    {
        //Fait baisser le timer
        //Si il est a 0 on peut a nouveau attaquer
        //Si le timer loop il recommencer tout seule 
        if (gameManager.paused || _canStart == false) return;
        
        currentTime -= Time.deltaTime;
        if (currentTime <= 0f && finished == false)
        {
            finished = true;
            if (OnTimeout != null) OnTimeout();
            if (loop) Play();
        }
    }
}