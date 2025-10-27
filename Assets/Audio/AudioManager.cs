using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("--------------- AUDIO SOURCE ---------------")]
    [SerializeField] private AudioSource BGMSource;
    [SerializeField] private AudioSource SFXSource;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("--------------- AUDIO CLIPS ---------------")]
    public AudioClip background;
    public AudioClip doorOpens;
    public AudioClip moonDamage;

    [Header("--------------- MUSIC SETTINGS ---------------")]
    [SerializeField] private float fadeDuration = 1f;

    
    private void Start()
    {
        if (BGMSource != null && background != null)
        {
            BGMSource.clip = background;
            BGMSource.Play();
        }

        float savedMusic = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVolume", 1f);

        if (bgmSlider != null) bgmSlider.value = savedMusic;
        if (sfxSlider != null) sfxSlider.value = savedSFX;

        SetBGMVolume();
        SetSFXVolume();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (SFXSource != null && clip != null)
            SFXSource.PlayOneShot(clip);
    }

    public void SetBGMVolume()
    {
        if (BGMSource != null && bgmSlider != null)
        {
            BGMSource.volume = bgmSlider.value;
            PlayerPrefs.SetFloat("MusicVolume", bgmSlider.value);
        }
    }

    public void SetSFXVolume()
    {
        if (SFXSource != null && sfxSlider != null)
        {
            SFXSource.volume = sfxSlider.value;
            PlayerPrefs.SetFloat("SFXVolume", sfxSlider.value);
        }
    }


    public void FadeOutMusicAndLoadScene()
    {
        if (BGMSource != null)
            StartCoroutine(FadeOutAndLoad());
    }

    private IEnumerator FadeOutAndLoad()
    {
        float startVolume = BGMSource.volume;

        while (BGMSource.volume > 0)
        {
            BGMSource.volume -= startVolume * Time.deltaTime / 2f;
            yield return null;
        }

        BGMSource.Stop();
        
    }

}
