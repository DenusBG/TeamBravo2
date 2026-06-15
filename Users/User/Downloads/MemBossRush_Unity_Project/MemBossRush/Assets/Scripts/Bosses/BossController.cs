// ============================================================
// BossController.cs — Логіка бою з босом
// Місце: Assets/Scripts/Bosses/BossController.cs
// Прикріпити до: GameObject "BossController" у сцені Battle
// ============================================================
using UnityEngine;
using UnityEngine.UI;

public class BossController : MonoBehaviour
{
    // ── Посилання (заповнити в Inspector) ───────────────────
    [Header("Visual")]
    [SerializeField] private Image bossImage;          // UI Image боса по центру
    [SerializeField] private Image backgroundImage;    // Фон сцени

    [Header("References")]
    [SerializeField] private ClickZone clickZone;      // Зона кліку
    [SerializeField] private ScreenShake screenShake;

    // ── Стан ────────────────────────────────────────────────
    private BossData    _data;
    private float       _currentHp;
    private float       _rageTimer;
    private bool        _rageActive;
    private bool        _isDead;
    private bool        _isBattleActive;

    // ── Unity Lifecycle ──────────────────────────────────────
    private void Start()
    {
        _data = GameManager.Instance?.CurrentBoss;
        if (_data == null) { Debug.LogError("BossController: No BossData!"); return; }

        InitBoss();
        SubscribeEvents();
    }

    private void Update()
    {
        if (!_isBattleActive || _isDead) return;
        TickRageTimer();
    }

    private void OnDestroy() => UnsubscribeEvents();

    // ── Ініціалізація ────────────────────────────────────────
    private void InitBoss()
    {
        _currentHp      = _data.maxHealth;
        _rageTimer      = _data.rageTimerSec;
        _rageActive     = false;
        _isDead         = false;
        _isBattleActive = true;

        UpdateVisuals();
        AudioManager.Instance?.PlayMusic(_data.bgMusic);
        EventBus.RaiseBossHealthChanged(_currentHp, _data.maxHealth);
        EventBus.RaiseTimerTick(_rageTimer);
    }

    // ── Підписки ─────────────────────────────────────────────
    private void SubscribeEvents()
    {
        EventBus.OnPlayerClicked += OnPlayerClicked;
    }

    private void UnsubscribeEvents()
    {
        EventBus.OnPlayerClicked -= OnPlayerClicked;
    }

    // ── Логіка бою ───────────────────────────────────────────
    private void OnPlayerClicked(int rawDamage)
    {
        if (_isDead || !_isBattleActive) return;

        int totalDamage = UpgradeManager.Instance != null
            ? UpgradeManager.Instance.ApplyDamageMultiplier(rawDamage)
            : rawDamage;

        _currentHp = Mathf.Max(0f, _currentHp - totalDamage);

        AudioManager.Instance?.PlaySFX(_data.hitSound);
        screenShake?.Shake(0.15f, 0.1f);
        UpdateVisuals();

        EventBus.RaiseBossHealthChanged(_currentHp, _data.maxHealth);

        if (_currentHp <= 0f) HandleBossDeath();
    }

    private void TickRageTimer()
    {
        _rageTimer -= Time.deltaTime;
        EventBus.RaiseTimerTick(_rageTimer);

        // Активуємо лють на половині таймера
        if (!_rageActive && _rageTimer <= _data.rageTimerSec * 0.5f)
        {
            _rageActive = true;
            AudioManager.Instance?.PlaySFX(_data.rageSound);
            EventBus.RaiseBossRageStart();
            UpdateVisuals();
        }

        if (_rageTimer <= 0f) HandlePlayerDeath();
    }

    private void HandleBossDeath()
    {
        _isDead         = true;
        _isBattleActive = false;

        AudioManager.Instance?.PlaySFX(_data.deathSound);
        AudioManager.Instance?.StopMusic();

        EventBus.RaiseBossDefeated();
        GameManager.Instance?.HandleBossDefeated(_data.coinsOnKill);
    }

    private void HandlePlayerDeath()
    {
        _isBattleActive = false;
        EventBus.RaisePlayerDied();
        GameManager.Instance?.HandlePlayerDefeated();
    }

    // ── Візуал ───────────────────────────────────────────────
    private void UpdateVisuals()
    {
        if (bossImage != null)
            bossImage.sprite = _data.GetSpriteForHealth(_currentHp, _rageActive);

        if (backgroundImage != null && _data.background != null)
            backgroundImage.sprite = _data.background;
    }
}
