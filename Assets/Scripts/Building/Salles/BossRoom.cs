using UnityEngine;

public class BossRoom : MonoBehaviour
{
    public Cooldown timeToRespawn;
    [SerializeField] private Boss boss;
    private bool readyToRespawn;
    [SerializeField] private GameObject worldSpaceKey;

    void Start()
    {
        timeToRespawn.OnTimeout = RespawnBossReady;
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
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && readyToRespawn)
        {
            worldSpaceKey.SetActive(false);
        }
    }
}
