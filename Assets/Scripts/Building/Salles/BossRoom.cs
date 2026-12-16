using UnityEngine;
using UnityEngine.InputSystem;

public class BossRoom : MonoBehaviour
{
    public Cooldown timeToRespawn;
    [SerializeField] private Boss boss;
    private bool readyToRespawn = false;
    bool playerIn = false;
    [SerializeField] private GameObject worldSpaceKey;
    private InputAction spawnInput;

    void Start()
    {
        timeToRespawn.OnTimeout = RespawnBossReady;
        spawnInput = InputSystem.actions["Construction"];
    }

    void Update()
    {
        if (playerIn && PlayerBuilding.instance.numberMaterial != PlayerBuilding.instance.requarieredMaterial &&
            spawnInput.triggered)
        {
            RespawnBoss();
        }
    }

    public void BossDied()
    {
        timeToRespawn.Play();
    }

    public void RespawnBossReady()
    {
        readyToRespawn = true;
    }

    public void RespawnBoss()
    {
        boss.Revive();
        readyToRespawn = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && readyToRespawn)
        {
            worldSpaceKey.SetActive(true);
            playerIn = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && readyToRespawn)
        {
            worldSpaceKey.SetActive(false);
            playerIn = false;
        }
    }
}
