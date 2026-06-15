// ============================================================
// UpgradeData.cs — ScriptableObject для одного апгрейду
// Місце: Assets/Scripts/Upgrades/UpgradeData.cs
// ============================================================
using UnityEngine;

[CreateAssetMenu(menuName = "MemBossRush/UpgradeData", fileName = "Upgrade_New")]
public class UpgradeData : ScriptableObject
{
    [Header("Info")]
    public string upgradeName = "Новий апгрейд";
    [TextArea(1, 3)]
    public string description  = "Опис апгрейду";
    public Sprite icon;

    [Header("Тип апгрейду")]
    public UpgradeType upgradeType = UpgradeType.ClickDamage;

    [Header("Рівні (Level 0 = не куплено)")]
    public int   maxLevel   = 5;
    public int[] costs;           // Ціна кожного рівня [0..maxLevel-1]
    public float[] values;        // Значення на кожному рівні

    // ── Хелпери ─────────────────────────────────────────────
    public bool  IsMaxLevel(int currentLevel)     => currentLevel >= maxLevel;
    public int   GetCost(int currentLevel)        => currentLevel < costs.Length  ? costs[currentLevel]  : 0;
    public float GetValue(int currentLevel)       => currentLevel < values.Length ? values[currentLevel] : 0f;
}

public enum UpgradeType
{
    ClickDamage,        // Збільшує damage per click
    DamageMultiplier,   // Множник всього damage
    TimerBonus,         // Додає секунди до таймера
    CoinMultiplier      // Множник монет за перемогу
}

// ============================================================
// UpgradeManager.cs — Менеджер всіх апгрейдів
// Місце: Assets/Scripts/Upgrades/UpgradeManager.cs
// ============================================================
using UnityEngine;
using System.Collections.Generic;

public class UpgradeManager : MonoBehaviour
{
    // ── Singleton ───────────────────────────────────────────
    public static UpgradeManager Instance { get; private set; }

    [Header("Всі апгрейди (SO)")]
    [SerializeField] private UpgradeData[] allUpgrades;

    // ── Збереження рівнів ────────────────────────────────────
    private Dictionary<string, int> _levels = new();   // upgradeName → currentLevel

    // ── Unity Lifecycle ──────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        LoadLevels();
    }

    // ── Публічний API ────────────────────────────────────────

    public UpgradeData[] GetAllUpgrades() => allUpgrades;

    public int GetLevel(UpgradeData data) =>
        _levels.TryGetValue(data.upgradeName, out int lvl) ? lvl : 0;

    /// <summary>Купує один рівень апгрейду. Повертає true при успіху.</summary>
    public bool PurchaseUpgrade(UpgradeData data)
    {
        int currentLevel = GetLevel(data);
        if (data.IsMaxLevel(currentLevel)) return false;

        int cost = data.GetCost(currentLevel);
        if (!GameManager.Instance.SpendCoins(cost)) return false;

        _levels[data.upgradeName] = currentLevel + 1;
        SaveLevels();
        EventBus.RaiseUpgradePurchased();
        return true;
    }

    // ── Застосування апгрейдів ───────────────────────────────

    /// <summary>Damage per click з урахуванням апгрейдів.</summary>
    public int GetCurrentClickDamage()
    {
        int baseDmg = 10;
        foreach (var upg in allUpgrades)
        {
            if (upg.upgradeType != UpgradeType.ClickDamage) continue;
            int lvl = GetLevel(upg);
            if (lvl > 0) baseDmg += (int)upg.GetValue(lvl - 1);
        }
        return baseDmg;
    }

    /// <summary>Застосовує множники до damage.</summary>
    public int ApplyDamageMultiplier(int rawDamage)
    {
        float multiplier = 1f;
        foreach (var upg in allUpgrades)
        {
            if (upg.upgradeType != UpgradeType.DamageMultiplier) continue;
            int lvl = GetLevel(upg);
            if (lvl > 0) multiplier += upg.GetValue(lvl - 1);
        }
        return Mathf.RoundToInt(rawDamage * multiplier);
    }

    /// <summary>Бонус часу від апгрейдів.</summary>
    public float GetTimerBonus()
    {
        float bonus = 0f;
        foreach (var upg in allUpgrades)
        {
            if (upg.upgradeType != UpgradeType.TimerBonus) continue;
            int lvl = GetLevel(upg);
            if (lvl > 0) bonus += upg.GetValue(lvl - 1);
        }
        return bonus;
    }

    /// <summary>Множник монет.</summary>
    public float GetCoinMultiplier()
    {
        float mult = 1f;
        foreach (var upg in allUpgrades)
        {
            if (upg.upgradeType != UpgradeType.CoinMultiplier) continue;
            int lvl = GetLevel(upg);
            if (lvl > 0) mult += upg.GetValue(lvl - 1);
        }
        return mult;
    }

    // ── Save / Load ──────────────────────────────────────────
    private void SaveLevels()
    {
        foreach (var pair in _levels)
            PlayerPrefs.SetInt("upg_" + pair.Key, pair.Value);
        PlayerPrefs.Save();
    }

    private void LoadLevels()
    {
        _levels.Clear();
        if (allUpgrades == null) return;
        foreach (var upg in allUpgrades)
        {
            int saved = PlayerPrefs.GetInt("upg_" + upg.upgradeName, 0);
            if (saved > 0) _levels[upg.upgradeName] = saved;
        }
    }
}
