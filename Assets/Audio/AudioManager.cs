using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("---------------AUDIO SOURCE---------------")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;


    [Header("---------------AUDIO CLIPS---------------")]
    public AudioClip mainMenuMusic;
    public AudioClip scene1Music;
    public AudioClip scene2Music;
    public AudioClip scene3Music;
    public AudioClip dialougeVoice;
    public AudioClip zombie1;
    public AudioClip zombie2;
    public AudioClip zombie3;
    public AudioClip zombie4;
    public AudioClip zombie5;
    public AudioClip explosion;
    public AudioClip moonImpact;
    public AudioClip impact;
    public AudioClip doorOpen;
    public AudioClip doorLock;
    public AudioClip doorUnlock;
    public AudioClip doorBroken; ///////////////////////////
    public AudioClip pickUp;
    public AudioClip teleport;
    public AudioClip shoot;
    public AudioClip warning;
    public AudioClip select;
    public AudioClip passcodeCorrect;
    public AudioClip minigameWin;




    [Header("---------------AUDIO SLIDERS---------------")]
    [SerializeField] private AudioMixer mixerAudio;
    [SerializeField] private Slider Slider;



    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }


    void Start()
    {
        float savedMusic = PlayerPrefs.GetFloat("music", 1f);
        
        if (Slider != null)
        {
            Slider.value = savedMusic;
        }
    
        bgmSource.clip = mainMenuMusic;
        bgmSource.Play();

        HookSceneSlider();
    }


    public void MusicChangeVolume()
    {
        float bgmVolume = Slider.value;
        mixerAudio.SetFloat("MyExposedParam", Mathf.Log10(bgmVolume) * 20);
        PlayerPrefs.SetFloat("music", bgmVolume);
    }

    public void PlaySFX(AudioClip clipp)
    {
        sfxSource.PlayOneShot(clipp);
    }


    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void StopMusic()
    {
        if (bgmSource.isPlaying)
        {
            bgmSource.Stop();
            Debug.Log("⏹ Music stopped!");
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Main Menu")
        {
            if (bgmSource.clip != mainMenuMusic)
            {
                bgmSource.clip = mainMenuMusic;
                bgmSource.Play();
            }
        }
        else if (scene.name == "scene 1")
        {
            if (bgmSource.clip != scene1Music)
            {
                bgmSource.clip = scene1Music;
                bgmSource.Play();
            }
        }
        else if (scene.name == "scene 2")
        {
            if (bgmSource.clip != scene2Music)
            {
                bgmSource.clip = scene2Music;
                bgmSource.Play();
            }
        }
        else if (scene.name == "scene 3")
        {
            if (bgmSource.clip != scene3Music)
            {
                bgmSource.clip = scene3Music;
                bgmSource.Play();
            }
        }

        HookSceneSlider();
    }


    public void HookSceneSlider()
    {
        // Finds the first active Slider in the currently loaded scene
        Slider sceneSlider = FindObjectOfType<Slider>();
        if (sceneSlider == null)
        {
            // No slider in this scene (maybe a scene without UI). That's OK.
            return;
        }

        // Remove existing listeners on that scene's slider to avoid duplicated calls
        sceneSlider.onValueChanged.RemoveAllListeners();

        // Assign the manager's Slider reference to the scene slider
        Slider = sceneSlider;

        // Restore saved value and update mixer immediately
        float savedMusic = PlayerPrefs.GetFloat("music", 1f);
        Slider.value = savedMusic;
        MusicChangeVolume(); // make sure mixer uses the restored value right away

        // Add listener so when the user moves the slider, our method runs
        Slider.onValueChanged.AddListener(delegate { MusicChangeVolume(); });

        Debug.Log("🎧 Slider hooked successfully!");
    }


}
