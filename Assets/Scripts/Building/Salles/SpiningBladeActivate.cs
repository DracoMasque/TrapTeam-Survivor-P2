using DG.Tweening;
using UnityEngine;

public class SpiningBladeActivate : MonoBehaviour
{
    public Cooldown cooldown;
    public BoxCollider2D spiningBlade;
    private GameManager gameManager;
    
    private Animation anim;
    private Animation animBlade;
    [SerializeField] private Animation flameL;
    [SerializeField] private Animation flameR;
    private SpinningFlameAnim flameLScript;
    private SpinningFlameAnim flameRScript;

    public AudioSource flameSound;
    
    void Start()
    {
        cooldown = GetComponent<Cooldown>();
        cooldown.OnTimeout = ActivatePique;
        gameManager = GameManager.instance;
        anim = GetComponent<Animation>();
        animBlade = spiningBlade.GetComponent<Animation>();
        flameLScript = flameL.GetComponent<SpinningFlameAnim>();
        flameRScript = flameR.GetComponent<SpinningFlameAnim>();
    }
    
    void ActivatePique()
    {
        if (gameManager.paused)
        {
            return;
        }
        spiningBlade.enabled = !spiningBlade.enabled;
        if (spiningBlade.enabled)
        {
            anim.Play("SpiningBlade");
            animBlade.Play("SpiningBlade");
            
            flameL.Play("SpinningFlameIntro");
            flameR.Play("SpinningFlameIntro");
            
            flameSound.Play();
        }
        else
        {
            flameLScript.Empty();
            flameRScript.Empty();
        }
        cooldown.Play();
    }
}
