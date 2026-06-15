// ============================================================
// ScreenShake.cs — Тряска екрана при ударі
// Місце: Assets/Scripts/Utils/ScreenShake.cs
// Прикріпити до: Main Camera або Canvas
// ============================================================
using UnityEngine;
using System.Collections;

public class ScreenShake : MonoBehaviour
{
    private Vector3        _originalPosition;
    private Coroutine      _shakeCoroutine;

    private void Awake() => _originalPosition = transform.localPosition;

    /// <summary>Запустити тряску. duration — секунди, magnitude — сила.</summary>
    public void Shake(float duration = 0.15f, float magnitude = 0.1f)
    {
        if (_shakeCoroutine != null) StopCoroutine(_shakeCoroutine);
        _shakeCoroutine = StartCoroutine(DoShake(duration, magnitude));
    }

    private IEnumerator DoShake(float duration, float magnitude)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;
            transform.localPosition = _originalPosition + new Vector3(x, y, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = _originalPosition;
    }
}

// ============================================================
// ClickEffectPool.cs — Object Pool для ефектів кліку
// Місце: Assets/Scripts/Utils/ClickEffectPool.cs
// ============================================================
using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ClickEffectPool : MonoBehaviour
{
    [SerializeField] private GameObject effectPrefab;   // Prefab з TextMeshPro "-10"
    [SerializeField] private Canvas     canvas;
    [SerializeField] private int        poolSize = 15;

    private Queue<GameObject> _pool = new();

    private void Awake()
    {
        for (int i = 0; i < poolSize; i++)
        {
            var obj = Instantiate(effectPrefab, canvas.transform);
            obj.SetActive(false);
            _pool.Enqueue(obj);
        }
    }

    /// <summary>Показати ефект у screenPosition (Screen Space).</summary>
    public void Spawn(Vector2 screenPos, int damage = 0)
    {
        if (_pool.Count == 0) return;

        var obj = _pool.Dequeue();
        obj.transform.position = screenPos;
        obj.SetActive(true);

        var tmp = obj.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null && damage > 0) tmp.text = $"-{damage}";

        StartCoroutine(ReturnToPool(obj, 0.7f));
    }

    private System.Collections.IEnumerator ReturnToPool(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
        _pool.Enqueue(obj);
    }
}

// ============================================================
// SaveSystem.cs — Проста система збереження (PlayerPrefs)
// Місце: Assets/Scripts/Utils/SaveSystem.cs
// ============================================================
using UnityEngine;

public static class SaveSystem
{
    private const string KEY_BOSS  = "save_bossIndex";
    private const string KEY_COINS = "save_coins";

    public static void Save(GameManager gm)
    {
        PlayerPrefs.SetInt(KEY_BOSS,  gm.GetSaveBossIndex());
        PlayerPrefs.SetInt(KEY_COINS, gm.GetSaveCoins());
        PlayerPrefs.Save();
        Debug.Log($"[SaveSystem] Saved: boss={gm.GetSaveBossIndex()}, coins={gm.GetSaveCoins()}");
    }

    public static void Load(GameManager gm)
    {
        int bossIndex = PlayerPrefs.GetInt(KEY_BOSS,  0);
        int coins     = PlayerPrefs.GetInt(KEY_COINS, 0);
        gm.LoadSaveData(bossIndex, coins);
        Debug.Log($"[SaveSystem] Loaded: boss={bossIndex}, coins={coins}");
    }

    public static void DeleteAll()
    {
        PlayerPrefs.DeleteKey(KEY_BOSS);
        PlayerPrefs.DeleteKey(KEY_COINS);
        PlayerPrefs.Save();
        Debug.Log("[SaveSystem] Save deleted.");
    }
}

// ============================================================
// AudioManager.cs — Звуковий менеджер
// Місце: Assets/Scripts/Audio/AudioManager.cs
// ============================================================
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float musicVolume  = 0.7f;
    [Range(0f, 1f)] public float sfxVolume    = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null || musicSource == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip   = clip;
        musicSource.loop   = true;
        musicSource.volume = musicVolume * masterVolume;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource?.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume * masterVolume);
    }

    public void SetMasterVolume(float v)
    {
        masterVolume        = Mathf.Clamp01(v);
        if (musicSource != null) musicSource.volume = musicVolume * masterVolume;
    }
}
