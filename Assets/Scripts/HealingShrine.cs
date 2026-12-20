using System.Collections;
using UnityEngine;

/// <summary>
/// Святыня-лекарь (активация кнопкой E): лечит ПОСТЕПЕННО —
/// healPerTick каждые tickInterval сек, пока не наберётся totalHeal.
/// Одноразовая: после активации сереет. Навигация — стрелка ShrineGuide.
/// Juice: чайм при активации + тихий тик на каждую порцию лечения.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class HealingShrine : MonoBehaviour
{
    [Header("Лечение")]
    [SerializeField] private int totalHeal = 50;
    [SerializeField] private int healPerTick = 10;
    [SerializeField] private float tickInterval = 1f;
    [SerializeField] private bool oneTimeUse = true;

    private bool playerInRange = false;
    private bool used = false;
    private PlayerHealth playerHealth;

    /// <summary>Использована ли святыня (нужно ShrineGuide).</summary>
    public bool IsUsed => used;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerHealth = playerObj.GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (used || !playerInRange || playerHealth == null) return;
        if (playerHealth.CurrentHealth >= playerHealth.MaxHealth) return;   // полное HP — не тратим

        if (Input.GetKeyDown(KeyCode.E))
        {
            DebugLogger.Log($"[HealingShrine] Активировано! Лечение: {healPerTick} HP каждые {tickInterval} сек.");
            AudioManager.Instance.PlayHeal();
            StartCoroutine(HealOverTime());

            if (oneTimeUse)
            {
                used = true;
                GetComponent<SpriteRenderer>().color = Color.gray;   // Визуально «потрашено»
            }
        }
    }

    /// <summary>Постепенное лечение: тики каждую секунду до totalHeal.</summary>
    private IEnumerator HealOverTime()
    {
        int healedTotal = 0;
        while (healedTotal < totalHeal)
        {
            yield return new WaitForSeconds(tickInterval);

            if (playerHealth == null || playerHealth.IsDead) yield break;

            int amount = Mathf.Min(healPerTick, totalHeal - healedTotal);
            playerHealth.Heal(amount);
            AudioManager.Instance.PlayHealTick();
            healedTotal += amount;
        }
        DebugLogger.Log($"[HealingShrine] Лечение завершено: +{healedTotal} HP.");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = false;
    }
}