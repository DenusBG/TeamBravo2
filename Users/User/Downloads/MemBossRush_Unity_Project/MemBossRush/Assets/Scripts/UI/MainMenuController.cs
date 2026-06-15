// ============================================================
// MainMenuController.cs — Головне меню
// Місце: Assets/Scripts/UI/MainMenuController.cs
// ============================================================
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI currentBossLabel;
    [SerializeField] private TextMeshProUGUI coinsLabel;
    [SerializeField] private Button          playButton;
    [SerializeField] private Button          resetButton;    // Для дебагу

    private void Start()
    {
        RefreshUI();
        EventBus.OnCoinsChanged += _ => RefreshUI();
    }

    private void OnDestroy()
    {
        EventBus.OnCoinsChanged -= _ => RefreshUI();
    }

    private void RefreshUI()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        coinsLabel.text = $"💰 {gm.Coins}";

        if (gm.CurrentBoss != null)
            currentBossLabel.text = $"Наступний ворог: {gm.CurrentBoss.bossName}";
        else
            currentBossLabel.text = "Всі переможені! 🏆";
    }

    // ── Кнопки ───────────────────────────────────────────────
    public void OnPlayButton()
    {
        GameManager.Instance?.StartBattle();
    }

    public void OnResetButton()
    {
        SaveSystem.DeleteAll();
        // Скидаємо апгрейди
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        RefreshUI();
        Debug.Log("[MainMenu] Save reset!");
    }
}
