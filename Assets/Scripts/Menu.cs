using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Menu : MonoBehaviour
{
    public AudioMixer mainMixer;
    public Slider mainSlider;
    public AudioMixer musicMixer;
    public Slider musicSlider;
    public AudioMixer effectMixer;
    public Slider effectSlider;
   
    private void Start()
    {
        mainMixer.SetFloat("MainVolume", Mathf.Log10(PlayerPrefs.GetFloat("MainVolume",1)) * 20);
        mainSlider.value = PlayerPrefs.GetFloat("MainVolume");
        musicMixer.SetFloat("MusiqueVolume", Mathf.Log10(PlayerPrefs.GetFloat("MusiqueVolume",1)) * 20);
        musicSlider.value = PlayerPrefs.GetFloat("MusiqueVolume");
        effectMixer.SetFloat("EffectVolume", Mathf.Log10(PlayerPrefs.GetFloat("EffectVolume",1)) * 20);
        effectSlider.value = PlayerPrefs.GetFloat("EffectVolume");
        
    }
    
    public void NewGame(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    
    public void QuitGame()
    {
        Application.Quit();
    }
    
    public void OnChangeMainSlider(float value)
    {
        mainMixer.SetFloat("MainVolume", Mathf.Log10(value) * 20);
        if (value == 0)
        {
            mainMixer.SetFloat("MainVolume", -80);
        }
        PlayerPrefs.SetFloat("MainVolume", value);
        PlayerPrefs.Save();
    }
    
    public void OnChangeMusiqueSlider(float value)
    {
        musicMixer.SetFloat("MusiqueVolume", Mathf.Log10(value) * 20);
        if (value == 0)
        {
            musicMixer.SetFloat("MusiqueVolume", -80);
        }
        PlayerPrefs.SetFloat("MusiqueVolume", value);
        PlayerPrefs.Save();
    }
    
    public void OnChangeEffectSlider(float value)
    {
        effectMixer.SetFloat("EffectVolume", Mathf.Log10(value) * 20);
        if (value == 0)
        {
            effectMixer.SetFloat("EffectVolume", -80);
        }
        PlayerPrefs.SetFloat("EffectVolume", value);
        PlayerPrefs.Save();
    }
    
}
