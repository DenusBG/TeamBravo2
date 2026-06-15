// ============================================================
// ClickZone.cs — Зона кліку по босу
// Місце: Assets/Scripts/Bosses/ClickZone.cs
// Прикріпити до: UI Button або Image з Raycast Target = true
// ============================================================
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClickZone : MonoBehaviour, IPointerClickHandler, IPointerDownHandler
{
    [Header("Base Damage (до апгрейдів)")]
    [SerializeField] private int baseDamage = 10;

    [Header("Click VFX")]
    [SerializeField] private ClickEffectPool clickEffectPool;

    // ── IPointerClickHandler ──────────────────────────────────
    public void OnPointerClick(PointerEventData eventData)
    {
        // Спавнимо ефект у місці кліку
        clickEffectPool?.Spawn(eventData.position);
    }

    // ── IPointerDownHandler ───────────────────────────────────
    public void OnPointerDown(PointerEventData eventData)
    {
        // Відразу при натисканні — швидший фідбек
        int dmg = UpgradeManager.Instance != null
            ? UpgradeManager.Instance.GetCurrentClickDamage()
            : baseDamage;

        EventBus.RaisePlayerClicked(dmg);
    }
}
