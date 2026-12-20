using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// HP врага (максимум — из EnemyStats) + дроп монеток.
/// Сообщает о смерти через событие OnDied (подписан EnemyFSM).
/// Juice: разлёт частиц, звук взрыва, тряска, всплывающий «+10»,
/// двойная белая вспышка спрайта перед уничтожением.
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private EnemyStats stats;
    [SerializeField] private GameObject[] dropPrefabs;
    [SerializeField] private float dropSpread = 0.5f;

    [Header("Juice")]
    [SerializeField] private ParticleSystem burstPrefab;      // EnemyBurst
    [SerializeField] private GameObject floatingTextPrefab;   // FloatingText (пока None — частицы следующим шагом)
    [SerializeField, Range(0f, 0.5f)] private float deathShake = 0.15f;
    [SerializeField] private float flashDuration = 0.08f;

    private int currentHealth;
    private TMP_Text healthText;

    /// <summary>Событие смерти (подписывается EnemyFSM).</summary>
    public event System.Action OnDied;

    private void Awake()
    {
        currentHealth = stats.MaxHealth;
        healthText = GetComponentInChildren<TMP_Text>();
    }

    private void Start()
    {
        UpdateText();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        DebugLogger.Log($"[EnemyHealth] Враг получил {damage} урона. HP: {currentHealth}/{stats.MaxHealth}");
        UpdateText();

        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        DebugLogger.Log("[EnemyHealth] Враг уничтожен! Выпал бонус.");

        // --- Juice ---
        if (burstPrefab != null)
            Instantiate(burstPrefab, transform.position, Quaternion.identity);
        AudioManager.Instance.PlayExplosion();
        CameraShake.Instance.Shake(deathShake, 0.15f);
        if (floatingTextPrefab != null)
        {
            var ft = Instantiate(floatingTextPrefab, transform.position + Vector3.up * 0.6f, Quaternion.identity);
            ft.GetComponent<FloatingText>().Init("+10");
        }
        StartCoroutine(WhiteFlash());

        // --- Дроп ---
        if (dropPrefabs != null && dropPrefabs.Length > 0)
        {
            var drop = dropPrefabs[Random.Range(0, dropPrefabs.Length)];
            Vector3 pos = transform.position + (Vector3)(Random.insideUnitCircle * dropSpread);
            Instantiate(drop, pos, Quaternion.identity);
        }

        OnDied?.Invoke();

        // Визуал смерти: коллайдер off, пауза 0.5 сек на «серое» состояние
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 0.5f);
    }

    /// <summary>Двойная белая вспышка спрайта — подтверждение попадания.</summary>
    private IEnumerator WhiteFlash()
    {
        var sr = GetComponent<SpriteRenderer>();
        Color orig = sr.color;
        for (int i = 0; i < 2; i++)
        {
            sr.color = Color.white;
            yield return new WaitForSeconds(flashDuration);
            sr.color = orig;
            yield return new WaitForSeconds(flashDuration);
        }
    }

    private void UpdateText()
    {
        if (healthText != null)
            healthText.text = $"{Mathf.Max(currentHealth, 0)}/{stats.MaxHealth}";
    }
}