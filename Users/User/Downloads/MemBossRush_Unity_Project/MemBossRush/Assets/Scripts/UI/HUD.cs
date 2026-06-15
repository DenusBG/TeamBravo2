// ============================================================
// HUD.cs — Головний UI під час бою
// Місце: Assets/Scripts/UI/HUD.cs
// ============================================================
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [Header("Boss Info")]
    [SerializeField] private TextMeshProUGUI bossNameText;
    [SerializeField] private TextMeshProUGUI damagePopupPrefab;   // TMP prefab (optional)

    [Header("Coins")]
    [SerializeField] private TextMeshProUGUI coinsText;

    [Header("Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;
    [SerializeField] private GameObject pausePanel;

    // ── Unity Lifecycle ──────────────────────────────────────
    private void Start()
    {
        victoryPanel?.SetActive(false);
        defeatPanel?.SetActive(false);
        pausePanel?.SetActive(false);

        if (GameManager.Instance?.CurrentBoss != null)
            bossNameText.text = GameManager.Instance.CurrentBoss.bossName;

        RefreshCoins(GameManager.Instance?.Coins ?? 0);
        SubscribeEvents();
    }

    private void OnDestroy() => UnsubscribeEvents();

    // ── Підписки ─────────────────────────────────────────────
    private void SubscribeEvents()
    {
        EventBus.OnBossDefeated  += OnBossDefeated;
        EventBus.OnPlayerDied    += OnPlayerDied;
        EventBus.OnCoinsChanged  += RefreshCoins;
        EventBus.OnPlayerClicked += ShowDamageNumber;
    }

    private void UnsubscribeEvents()
    {
        EventBus.OnBossDefeated  -= OnBossDefeated;
        EventBus.OnPlayerDied    -= OnPlayerDied;
        EventBus.OnCoinsChanged  -= RefreshCoins;
        EventBus.OnPlayerClicked -= ShowDamageNumber;
    }

    // ── Handlers ─────────────────────────────────────────────
    private void OnBossDefeated()  => victoryPanel?.SetActive(true);
    private void OnPlayerDied()    => defeatPanel?.SetActive(true);
    private void RefreshCoins(int total) => coinsText.text = $"💰 {total}";

    private void ShowDamageNumber(int dmg)
    {
        // Простий лог — для повного VFX використовуй ClickEffectPool
        Debug.Log($"[HUD] Damage: -{dmg}");
    }

    // ── Кнопки ───────────────────────────────────────────────
    public void OnNextBossButton()  => GameManager.Instance?.AdvanceToNextBoss();
    public void OnRetryButton()     => GameManager.Instance?.RetryBattle();
    public void OnMainMenuButton()  => GameManager.Instance?.GoToMainMenu();
    public void OnPauseButton()     => pausePanel?.SetActive(true);
    public void OnResumeButton()    => pausePanel?.SetActive(false);
}

// ============================================================
// HealthBar.cs — Смуга здоров'я боса
// Місце: Assets/Scripts/UI/HealthBar.cs
// ============================================================
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider     slider;
    [SerializeField] private Image      fillImage;
    [SerializeField] private TextMeshProUGUI hpText;

    [Header("Colors")]
    [SerializeField] private Color colorHigh    = new Color(1f, 0f, 0f);      // #FF0000
    [SerializeField] private Color colorMedium  = new Color(1f, 0.5f, 0f);    // Orange
    [SerializeField] private Color colorLow     = new Color(0.8f, 0f, 0f);    // Dark Red

    // ── Unity Lifecycle ──────────────────────────────────────
    private void OnEnable()  => EventBus.OnBossHealthChanged += UpdateHealth;
    private void OnDisable() => EventBus.OnBossHealthChanged -= UpdateHealth;

    // ── Оновлення ────────────────────────────────────────────
    private void UpdateHealth(float current, float max)
    {
        if (max <= 0) return;

        float pct = current / max;
        slider.value = pct;

        // Плавна зміна кольору
        if (fillImage != null)
        {
            fillImage.color = pct > 0.5f ? colorHigh
                            : pct > 0.25f ? colorMedium
                            : colorLow;
        }

        if (hpText != null)
            hpText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }
}

// ============================================================
// TimerUI.cs — Таймер (аркадний стиль)
// Місце: Assets/Scripts/UI/TimerUI.cs
// ============================================================
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TimerUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private Image           timerFill;    // Circular або linear fill

    [Header("Colors")]
    [SerializeField] private Color colorNormal  = new Color(1f, 0.84f, 0f);   // #FFD700 золотий
    [SerializeField] private Color colorDanger  = new Color(1f, 0f, 0f);       // #FF0000

    private float _maxTime;

    // ── Unity Lifecycle ──────────────────────────────────────
    private void Start()
    {
        _maxTime = GameManager.Instance?.CurrentBoss?.rageTimerSec ?? 30f;
    }

    private void OnEnable()  => EventBus.OnTimerTick += UpdateTimer;
    private void OnDisable() => EventBus.OnTimerTick -= UpdateTimer;

    // ── Оновлення ────────────────────────────────────────────
    private void UpdateTimer(float remaining)
    {
        remaining = Mathf.Max(0f, remaining);

        int sec = Mathf.CeilToInt(remaining);
        timerText.text = sec.ToString("D2");    // "07", "15" тощо

        float pct = _maxTime > 0 ? remaining / _maxTime : 0f;

        if (timerFill != null) timerFill.fillAmount = pct;

        // Небезпека: < 25% часу
        bool danger = pct < 0.25f;
        timerText.color          = danger ? colorDanger : colorNormal;
        if (timerFill != null) timerFill.color = danger ? colorDanger : colorNormal;

        // Трясіння тексту при небезпеці
        if (danger) timerText.transform.localPosition +=
            new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f);
    }
}

// ============================================================
// ShopUI.cs — Інтерфейс магазину апгрейдів
// Місце: Assets/Scripts/UI/ShopUI.cs
// ============================================================
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform   itemContainer;    // ScrollView Content
    [SerializeField] private ShopItemUI  itemPrefab;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private TextMeshProUGUI nextBossName;

    // ── Unity Lifecycle ──────────────────────────────────────
    private void Start()
    {
        BuildShop();
        RefreshCoins(GameManager.Instance?.Coins ?? 0);
        EventBus.OnCoinsChanged    += RefreshCoins;
        EventBus.OnUpgradePurchased += BuildShop;

        if (GameManager.Instance?.CurrentBoss != null)
            nextBossName.text = $"Наступний: {GameManager.Instance.CurrentBoss.bossName}";
    }

    private void OnDestroy()
    {
        EventBus.OnCoinsChanged    -= RefreshCoins;
        EventBus.OnUpgradePurchased -= BuildShop;
    }

    // ── Побудова списку ──────────────────────────────────────
    private void BuildShop()
    {
        // Очищаємо старі елементи
        foreach (Transform child in itemContainer) Destroy(child.gameObject);

        var upgrades = UpgradeManager.Instance?.GetAllUpgrades();
        if (upgrades == null) return;

        foreach (var upg in upgrades)
        {
            var item = Instantiate(itemPrefab, itemContainer);
            item.Setup(upg);
        }
    }

    private void RefreshCoins(int total) => coinsText.text = $"💰 {total}";

    // ── Кнопки ───────────────────────────────────────────────
    public void OnFightButton() => GameManager.Instance?.StartBattle();
}

// ============================================================
// ShopItemUI.cs — Один предмет у магазині
// Місце: Assets/Scripts/UI/ShopItemUI.cs
// ============================================================
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ShopItemUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image           iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI costText;
    [SerializeField] private Button          buyButton;

    private UpgradeData _data;

    public void Setup(UpgradeData data)
    {
        _data = data;
        Refresh();
        buyButton.onClick.AddListener(OnBuy);
    }

    private void OnBuy()
    {
        UpgradeManager.Instance?.PurchaseUpgrade(_data);
        Refresh();
    }

    private void Refresh()
    {
        if (_data == null) return;
        int lvl = UpgradeManager.Instance?.GetLevel(_data) ?? 0;

        iconImage.sprite   = _data.icon;
        iconImage.gameObject.SetActive(_data.icon != null);
        nameText.text      = _data.upgradeName;
        descText.text      = _data.description;
        levelText.text     = $"Рівень: {lvl} / {_data.maxLevel}";

        bool maxed = _data.IsMaxLevel(lvl);
        costText.text      = maxed ? "MAX" : $"💰 {_data.GetCost(lvl)}";
        buyButton.interactable = !maxed && (GameManager.Instance?.Coins >= _data.GetCost(lvl));
    }
}
