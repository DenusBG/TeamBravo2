// ============================================================
// EventBus.cs — Центральна шина подій (слабке зв'язування)
// Місце: Assets/Scripts/Core/EventBus.cs
// ============================================================
using System;

public static class EventBus
{
    // --- Бій ---
    public static event Action<float, float> OnBossHealthChanged;   // (current, max)
    public static event Action OnBossDefeated;
    public static event Action OnBossRageStart;
    public static event Action OnBossRageEnd;
    public static event Action<int> OnPlayerClicked;                // damage dealt
    public static event Action OnPlayerDied;                         // таймер вийшов

    // --- Прогрес ---
    public static event Action<int> OnCoinsChanged;                  // total coins
    public static event Action<int> OnBossUnlocked;                  // boss index
    public static event Action OnUpgradePurchased;

    // --- UI ---
    public static event Action<GameState> OnGameStateChanged;
    public static event Action<float> OnTimerTick;                   // remaining seconds

    // --- Виклики ---
    public static void RaiseBossHealthChanged(float cur, float max)   => OnBossHealthChanged?.Invoke(cur, max);
    public static void RaiseBossDefeated()                            => OnBossDefeated?.Invoke();
    public static void RaiseBossRageStart()                           => OnBossRageStart?.Invoke();
    public static void RaiseBossRageEnd()                             => OnBossRageEnd?.Invoke();
    public static void RaisePlayerClicked(int dmg)                    => OnPlayerClicked?.Invoke(dmg);
    public static void RaisePlayerDied()                              => OnPlayerDied?.Invoke();
    public static void RaiseCoinsChanged(int total)                   => OnCoinsChanged?.Invoke(total);
    public static void RaiseBossUnlocked(int idx)                     => OnBossUnlocked?.Invoke(idx);
    public static void RaiseUpgradePurchased()                        => OnUpgradePurchased?.Invoke();
    public static void RaiseGameStateChanged(GameState state)         => OnGameStateChanged?.Invoke(state);
    public static void RaiseTimerTick(float remaining)                => OnTimerTick?.Invoke(remaining);
}

// ============================================================
// GameState.cs — Перелік станів гри
// Місце: Assets/Scripts/Core/GameState.cs
// ============================================================
public enum GameState
{
    MainMenu,
    Battle,
    BossDefeated,
    PlayerDefeated,
    Shop,
    Paused
}
