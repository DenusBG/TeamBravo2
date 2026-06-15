using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip punchSound;

    [Header("UI Слайдери (Тільки для Меню)")]
    public Slider musicSlider;
    public Slider sfxSlider;

    void Awake()
    {
        // Робимо так, щоб музика не переривалася при переході між сценами
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (musicSource != null) musicSource.volume = PlayerPrefs.GetFloat("MusicVol", 0.5f);
        if (sfxSource != null) sfxSource.volume = PlayerPrefs.GetFloat("SfxVol", 1f);

        if (musicSlider != null) musicSlider.value = musicSource != null ? musicSource.volume : 0.5f;
        if (sfxSlider != null) sfxSlider.value = sfxSource != null ? sfxSource.volume : 1f;
    }

    public void PlayPunchSound()
    {
        if (sfxSource != null && punchSound != null)
        {
            sfxSource.PlayOneShot(punchSound);
        }
    }

    public void SetMusicVolume(float vol)
    {
        if (musicSource != null) musicSource.volume = vol;
        PlayerPrefs.SetFloat("MusicVol", vol);
    }

    public void SetSfxVolume(float vol)
    {
        if (sfxSource != null) sfxSource.volume = vol;
        PlayerPrefs.SetFloat("SfxVol", vol);
    }
}