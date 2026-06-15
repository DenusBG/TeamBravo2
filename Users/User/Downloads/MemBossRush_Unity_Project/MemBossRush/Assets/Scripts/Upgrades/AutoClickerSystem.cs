// ============================================================
// AutoClickerSystem.cs — Авто-клікер (бонусний апгрейд)
// Місце: Assets/Scripts/Upgrades/AutoClickerSystem.cs
// Прикріпити до: BattleSetup GO у сцені Battle
// ============================================================
using UnityEngine;

public class AutoClickerSystem : MonoBehaviour
{
    [SerializeField] private float clicksPerSecond = 0f;    // 0 = вимкнено

    private float _timer;
    private bool  _active;

    private void Start()
    {
        // Перевіряємо, чи куплено авто-клікер
        var upgManager = UpgradeManager.Instance;
        if (upgManager == null) return;

        // Шукаємо апгрейд типу AutoClicker
        foreach (var upg in upgManager.GetAllUpgrades())
        {
            if (upg.upgradeName == "Авто-удар" && upgManager.GetLevel(upg) > 0)
            {
                clicksPerSecond = 1f;
                _active = true;
                break;
            }
        }
    }

    private void Update()
    {
        if (!_active || clicksPerSecond <= 0f) return;

        _timer += Time.deltaTime;
        float interval = 1f / clicksPerSecond;

        if (_timer >= interval)
        {
            _timer -= interval;
            int dmg = UpgradeManager.Instance?.GetCurrentClickDamage() ?? 10;
            EventBus.RaisePlayerClicked(dmg);
        }
    }
}

// ============================================================
// BossIntroUI.cs — Показує цитату боса на початку бою
// Місце: Assets/Scripts/UI/BossIntroUI.cs
// ============================================================
using UnityEngine;
using TMPro;
using System.Collections;

public class BossIntroUI : MonoBehaviour
{
    [SerializeField] private GameObject     introPanel;
    [SerializeField] private TextMeshProUGUI introText;
    [SerializeField] private float          displayDuration = 2.5f;

    private void Start()
    {
        var boss = GameManager.Instance?.CurrentBoss;
        if (boss == null || introPanel == null) return;

        introText.text = $"\"{boss.introQuote}\"";
        introPanel.SetActive(true);
        StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        introPanel?.SetActive(false);
    }
}

// ============================================================
// BossDeathUI.cs — Показує цитату боса після поразки
// Місце: Assets/Scripts/UI/BossDeathUI.cs
// ============================================================
using UnityEngine;
using TMPro;

public class BossDeathUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI deathQuoteText;
    [SerializeField] private TextMeshProUGUI coinsEarnedText;

    private void OnEnable() => EventBus.OnBossDefeated += ShowDeathUI;
    private void OnDisable() => EventBus.OnBossDefeated -= ShowDeathUI;

    private void ShowDeathUI()
    {
        var boss = GameManager.Instance?.CurrentBoss;
        if (boss == null) return;

        if (deathQuoteText != null)
            deathQuoteText.text = $"\"{boss.deathQuote}\"";

        int earned = Mathf.RoundToInt(
            boss.coinsOnKill * (UpgradeManager.Instance?.GetCoinMultiplier() ?? 1f));
        if (coinsEarnedText != null)
            coinsEarnedText.text = $"+{earned} 💰";
    }
}

// ============================================================
// DamageNumberAnimator.cs — Анімація числа шкоди (popup)
// Місце: Assets/Scripts/UI/DamageNumberAnimator.cs
// Прикріпити до: EffectPopup Prefab
// ============================================================
using UnityEngine;
using TMPro;
using System.Collections;

public class DamageNumberAnimator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private float           riseSpeed    = 80f;
    [SerializeField] private float           fadeDuration = 0.6f;

    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null) _canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    private void OnEnable()
    {
        _canvasGroup.alpha = 1f;
        StartCoroutine(Animate());
    }

    public void SetDamage(int dmg) => text.text = $"-{dmg}";

    private IEnumerator Animate()
    {
        float elapsed = 0f;
        Vector3 startPos = transform.localPosition;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;

            transform.localPosition = startPos + Vector3.up * (riseSpeed * elapsed);
            _canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);

            yield return null;
        }

        gameObject.SetActive(false);
    }
}
