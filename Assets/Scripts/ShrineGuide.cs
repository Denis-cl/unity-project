using UnityEngine;

/// <summary>
/// Навигация к ближайшей святыне-лекарю.
/// Стрелка над игроком показывается ТОЛЬКО когда HP неполное
/// и существует неиспользованная святыня; вращается в её сторону.
/// При полном HP или отсутствии святынь — скрыта.
/// </summary>
public class ShrineGuide : MonoBehaviour
{
    [SerializeField] private PlayerHealth health;      // HP игрока
    [SerializeField] private Transform arrow;          // HealArrow (стрелка)
    [SerializeField, Tooltip("Как часто обновлять поиск святынь, сек")]
    private float refreshInterval = 0.25f;

    private HealingShrine[] shrines;
    private float nextRefreshTime;

    private void Start()
    {
        shrines = FindObjectsOfType<HealingShrine>();
        if (arrow != null) arrow.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (health == null || arrow == null) return;

        // --- Условие показа №1: HP полное → стрелки нет ---
        if (health.CurrentHealth >= health.MaxHealth)
        {
            arrow.gameObject.SetActive(false);
            return;
        }

        // Поиск святынь — не каждый кадр, а раз в refreshInterval
        if (Time.time >= nextRefreshTime)
        {
            nextRefreshTime = Time.time + refreshInterval;
            shrines = FindObjectsOfType<HealingShrine>();
        }

        // --- Ищем ближайшую НЕ использованную святыню ---
        HealingShrine nearest = null;
        float bestDist = float.MaxValue;

        foreach (var s in shrines)
        {
            if (s == null || s.IsUsed) continue;
            float d = Vector2.Distance(transform.position, s.transform.position);
            if (d < bestDist) { bestDist = d; nearest = s; }
        }

        // --- Условие показа №2: живых святынь нет → скрыть ---
        if (nearest == null)
        {
            arrow.gameObject.SetActive(false);
            return;
        }

        // --- Показываем и вращаем в сторону цели ---
        arrow.gameObject.SetActive(true);
        Vector2 dir = nearest.transform.position - transform.position;
        // Спрайт стрелки смотрит вверх, поэтому вычитаем 90°
        arrow.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f);
    }
}