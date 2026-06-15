using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Дані Босів")]
    public List<BossData> Bosses;
    private int currentBossIndex = 0;

    [Header("UI Елементи")]
    public Image BossImage;
    public Image HpFill;
    public TextMeshProUGUI HpText;
    public TextMeshProUGUI CoinsText;
    public TextMeshProUGUI TimerText;

    [Header("UI Магазину")]
    public TextMeshProUGUI UpgradeCostText;

    [Header("Ефекти та Звуки")]
    public Transform CameraTransform;
    public AudioSource hitAudioSource;

    [Header("Налаштування Балансу")]
    public int clickPower = 1;
    public int coinsPerClick = 1;
    public int bossDefeatReward = 20;

    [Header("Налаштування Магазину")]
    public int currentUpgradeCost = 10;
    public float costMultiplier = 1.5f;
    public int powerIncrease = 1;

    private float currentHp;
    private float maxHp;
    private int coins = 0;
    private float timeLeft;
    private bool isBossDead = false;

    private Vector3 originalBossPos;

    void Start()
    {
        if (BossImage != null)
        {
            originalBossPos = BossImage.transform.localPosition;
        }

        LoadBoss(currentBossIndex);
        UpdateUI();
    }

    void Update()
    {
        if (isBossDead) return;

        if (timeLeft > 0)
        {
            timeLeft -= Time.deltaTime;
            TimerText.text = "Час: " + Mathf.Ceil(timeLeft).ToString();
        }
        else
        {
            // ЧАС ВИЙШОВ! Крок назад для фарму.
            RestartCurrentBoss();
        }
    }

    // ОНОВЛЕНА ФУНКЦІЯ: Крок назад при програші
    private void RestartCurrentBoss()
    {
        Debug.Log("Час вийшов! Повертаємося на попереднього боса для фарму.");

        // Якщо це не найперший бос (індекс 0), відкидаємо гравця на рівень назад
        if (currentBossIndex > 0)
        {
            currentBossIndex--;
        }

        // Завантажуємо боса
        LoadBoss(currentBossIndex);
    }

    public void LoadBoss(int index)
    {
        if (index >= Bosses.Count)
        {
            Debug.Log("Всі боси переможені! Перемога!");
            TimerText.text = "ПЕРЕМОГА!";
            return;
        }

        BossData boss = Bosses[index];

        BossImage.sprite = boss.BossSprite;
        maxHp = boss.MaxHealth;
        currentHp = maxHp;
        timeLeft = boss.TimeLimit;
        isBossDead = false;

        UpdateUI();
    }

    public void OnBossClicked()
    {
        if (isBossDead || timeLeft <= 0) return;

        if (hitAudioSource != null) hitAudioSource.Play();

        if (CameraTransform != null)
        {
            CameraTransform.position = new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.2f, 0.2f), -10f);
            Invoke("ResetCamera", 0.05f);
        }

        if (BossImage != null)
        {
            float randomX = Random.Range(-15f, 15f);
            float randomY = Random.Range(-15f, 15f);
            BossImage.transform.localPosition = originalBossPos + new Vector3(randomX, randomY, 0);
            Invoke("ResetBossImage", 0.05f);
        }

        currentHp -= clickPower;
        coins += coinsPerClick;

        if (currentHp <= 0)
        {
            currentHp = 0;
            BossDefeated();
        }

        UpdateUI();
    }

    private void ResetCamera()
    {
        if (CameraTransform != null) CameraTransform.position = new Vector3(0, 0, -10f);
    }

    private void ResetBossImage()
    {
        if (BossImage != null) BossImage.transform.localPosition = originalBossPos;
    }

    private void BossDefeated()
    {
        isBossDead = true;
        coins += bossDefeatReward;
        currentBossIndex++;
        LoadBoss(currentBossIndex);
    }

    public void BuyUpgrade()
    {
        if (coins >= currentUpgradeCost)
        {
            coins -= currentUpgradeCost;
            clickPower += powerIncrease;
            currentUpgradeCost = Mathf.RoundToInt(currentUpgradeCost * costMultiplier);
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if (HpFill != null) HpFill.fillAmount = currentHp / maxHp;
        if (HpText != null) HpText.text = currentHp + " / " + maxHp;
        if (CoinsText != null) CoinsText.text = "Монети: " + coins;

        if (UpgradeCostText != null)
        {
            UpgradeCostText.text = "Покращити (Ціна: " + currentUpgradeCost + ")";
        }
    }
}