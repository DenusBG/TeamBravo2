// ============================================================
// GameManager.cs — Центральний менеджер гри (Singleton)
// Місце: Assets/Scripts/Core/GameManager.cs
// ============================================================
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // ── Singleton ───────────────────────────────────────────
    public static GameManager Instance { get; private set; }

    // ── Серіалізовані посилання ──────────────────────────────
    [Header("Boss Data")]
    [SerializeField] private BossData[] bosses;          // 5 SO, заповнюється в Inspector

    [Header("Upgrade Manager")]
    [SerializeField] private UpgradeManager upgradeManager;

    // ── Стан ────────────────────────────────────────────────
    public GameState CurrentState { get; private set; } = GameState.MainMenu;
    public int CurrentBossIndex   { get; private set; } = 0;
    public int Coins              { get; private set; } = 0;
    public BossData CurrentBoss   => bosses != null && CurrentBossIndex < bosses.Length
                                      ? bosses[CurrentBossIndex] : null;

    // ── Unity Lifecycle ──────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SaveSystem.Load(this);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ── Публічні методи ──────────────────────────────────────

    /// <summary>Починає бій з поточним босом.</summary>
    public void StartBattle()
    {
        if (CurrentBoss == null) { Debug.LogError("No boss data assigned!"); return; }
        ChangeState(GameState.Battle);
        SceneManager.LoadScene("Battle");
    }

    /// <summary>Викликається після перемоги над босом.</summary>
    public void HandleBossDefeated(int coinsEarned)
    {
        AddCoins(coinsEarned);
        SaveSystem.Save(this);
        ChangeState(GameState.BossDefeated);
    }

    /// <summary>Викликається коли таймер вийшов.</summary>
    public void HandlePlayerDefeated()
    {
        ChangeState(GameState.PlayerDefeated);
    }

    /// <summary>Переходить до магазину апгрейдів.</summary>
    public void OpenShop()
    {
        ChangeState(GameState.Shop);
        SceneManager.LoadScene("Shop");
    }

    /// <summary>Переходить до наступного боса або до переможного екрану.</summary>
    public void AdvanceToNextBoss()
    {
        CurrentBossIndex++;
        if (CurrentBossIndex >= bosses.Length)
        {
            // Всі боси переможені — кінцевий екран
            ChangeState(GameState.MainMenu);
            SceneManager.LoadScene("MainMenu"); // TODO: VictoryScene
            return;
        }
        EventBus.RaiseBossUnlocked(CurrentBossIndex);
        SaveSystem.Save(this);
        OpenShop();
    }

    /// <summary>Повторити поточний бій.</summary>
    public void RetryBattle()
    {
        ChangeState(GameState.Battle);
        SceneManager.LoadScene("Battle");
    }

    /// <summary>Повернутися до головного меню.</summary>
    public void GoToMainMenu()
    {
        ChangeState(GameState.MainMenu);
        SceneManager.LoadScene("MainMenu");
    }

    // ── Монети ───────────────────────────────────────────────
    public void AddCoins(int amount)
    {
        Coins += amount;
        EventBus.RaiseCoinsChanged(Coins);
    }

    public bool SpendCoins(int amount)
    {
        if (Coins < amount) return false;
        Coins -= amount;
        EventBus.RaiseCoinsChanged(Coins);
        SaveSystem.Save(this);
        return true;
    }

    // ── Save/Load helpers (використовується SaveSystem) ──────
    public int GetSaveBossIndex() => CurrentBossIndex;
    public int GetSaveCoins()     => Coins;

    public void LoadSaveData(int bossIndex, int coins)
    {
        CurrentBossIndex = Mathf.Clamp(bossIndex, 0, bosses != null ? bosses.Length - 1 : 0);
        Coins            = coins;
    }

    // ── Приватне ─────────────────────────────────────────────
    private void ChangeState(GameState newState)
    {
        CurrentState = newState;
        EventBus.RaiseGameStateChanged(newState);
    }
}
