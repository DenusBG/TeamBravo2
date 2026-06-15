using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI powerText;
    public TextMeshProUGUI upgradeCostText;

    private int upgradeCost;

    void Start()
    {
        UpdateShopUI();
    }

    public void PlayGame()
    {
        // Завантажуємо ігрову сцену
        SceneManager.LoadScene("GameScene");
    }

    public void BuyUpgrade()
    {
        // Перевіряємо, чи вистачає монет
        if (PlayerStats.Coins >= upgradeCost)
        {
            PlayerStats.Coins -= upgradeCost;
            PlayerStats.ClickPower += 5; // Кожен апгрейд дає +5 до сили
            UpdateShopUI();
        }
    }

    void UpdateShopUI()
    {
        upgradeCost = PlayerStats.ClickPower * 2; // Ціна зростає залежно від сили

        if (coinsText != null) coinsText.text = "Монети: " + PlayerStats.Coins;
        if (powerText != null) powerText.text = "Сила кліку: " + PlayerStats.ClickPower;
        if (upgradeCostText != null) upgradeCostText.text = "Ціна апгрейду: " + upgradeCost;
    }
}