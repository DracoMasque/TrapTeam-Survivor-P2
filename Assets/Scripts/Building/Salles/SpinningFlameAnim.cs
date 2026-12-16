using UnityEngine;

public class SpinningFlameAnim : MonoBehaviour
{
    [SerializeField] private Sprite[] spritesIntro;
    [SerializeField] private Sprite[] spritesFlame;
    private SpriteRenderer sr;
    private Animation anim;
    
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animation>();
    }
    
    void Intro1()
    {
        sr.sprite = spritesIntro[0];
    }
    void Intro2()
    {
        sr.sprite = spritesIntro[1];
    }
    void Intro3()
    {
        sr.sprite = spritesIntro[2];
    }

    void Intro4()
    {
        anim.Play("SpinningFlame");
    }
    void Flame1()
    {
        sr.sprite = spritesFlame[0];
    }
    void Flame2()
    {
        sr.sprite = spritesFlame[1];
    }
    void Flame3()
    {
        sr.sprite = spritesFlame[2];
    }

    void Flame4()
    {
        sr.sprite = spritesFlame[3];
    }
    
    public void Empty()
    {
        anim.Play("SpinningFlameOutro");
    }
}
