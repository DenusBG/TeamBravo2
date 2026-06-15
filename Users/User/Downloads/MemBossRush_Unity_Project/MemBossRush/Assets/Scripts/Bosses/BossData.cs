// ============================================================
// BossData.cs — ScriptableObject з даними боса
// Місце: Assets/Scripts/Bosses/BossData.cs
// Створити: Assets/ScriptableObjects/Bosses/ → ПКМ → Create → MemBossRush → BossData
// ============================================================
using UnityEngine;

[CreateAssetMenu(menuName = "MemBossRush/BossData", fileName = "Boss_New")]
public class BossData : ScriptableObject
{
    [Header("Identity")]
    public string bossName       = "Назва Друга";
    public int    bossIndex      = 0;

    [Header("Stats")]
    public float  maxHealth      = 1000f;
    public float  rageTimerSec   = 30f;   // Скільки секунд на вбивство (таймер)
    public int    coinsOnKill    = 100;

    [Header("Visuals — 3 фази")]
    public Sprite spriteNormal;    // 100% → 51% HP
    public Sprite spriteDamaged;   // 50%  → 1%  HP
    public Sprite spriteRage;      // Під час таймера (активна лють)

    [Header("Background")]
    public Sprite background;      // Темний абстрактний фон

    [Header("Sounds")]
    public AudioClip hitSound;
    public AudioClip deathSound;
    public AudioClip rageSound;
    public AudioClip bgMusic;

    [Header("Meme Text (необов'язково)")]
    [TextArea(2, 4)]
    public string introQuote  = "ТИ МОЙ ВОРОГ!";
    [TextArea(2, 4)]
    public string deathQuote  = "НООООО!!!";

    // ── Хелпер ──────────────────────────────────────────────
    /// <summary>Повертає потрібний спрайт за поточним відсотком HP.</summary>
    public Sprite GetSpriteForHealth(float currentHp, bool isRageActive)
    {
        if (isRageActive)          return spriteRage   != null ? spriteRage   : spriteNormal;
        float pct = currentHp / maxHealth;
        if (pct > 0.5f)            return spriteNormal  != null ? spriteNormal  : spriteRage;
        return                            spriteDamaged != null ? spriteDamaged : spriteNormal;
    }
}
