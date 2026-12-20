using UnityEngine;

/// <summary>
/// Здоровье игрока. HP, урон и НЕУЯЗВИМОСТЬ (щит).
/// Неуязвимость — метка времени (invulnerableUntil): удобно выводить остаток
/// секунд в UI. Пока щит активен: урон игнорируется, вокруг игрока горит ореол.
/// При HP = 0: событие OnDeath, остановка времени, поражение в консоль.
/// Juice: урон сопровождается тряской, hit-stop, красной вспышкой и звуком.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [Header("Ссылки")]
    [SerializeField] private PlayerStats stats;       // Ассет с параметрами
    [SerializeField] private GameObject shieldVisual; // Ореол (ShieldAura)

    [Header("Juice")]
    [SerializeField] private float damageShake = 0.25f;
    [SerializeField] private float damageShakeDuration = 0.2f;
    [SerializeField] private float hitStopDuration = 0.05f;

    private int currentHealth;
    private bool isDead = false;
    private float invulnerableUntil;
    private bool invulnWasActive = false;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => stats.MaxHealth;
    public bool IsDead => isDead;
    public bool IsInvulnerable => Time.time < invulnerableUntil;
    public float InvulnerableTimeLeft => Mathf.Max(0f, invulnerableUntil - Time.time);

    /// <summary>Состояние игрока — enum для читаемости.</summary>
    public enum PlayerState { Alive, Invulnerable, Dead }
    public PlayerState State =>
        isDead ? PlayerState.Dead
        : IsInvulnerable ? PlayerState.Invulnerable
        : PlayerState.Alive;

    /// <summary>Событие смерти: подписывается GameOverUI.</summary>
    public event System.Action OnDeath;

    private void Awake()
    {
        if (stats == null) DebugLogger.LogError("[PlayerHealth] Не назначен PlayerStats!");
        currentHealth = stats.MaxHealth;
    }

    private void Start()
    {
        DebugLogger.Log($"[PlayerHealth] Старт. HP: {currentHealth}/{MaxHealth}. Состояние: {State}");
    }

    private void Update()
    {
        bool active = IsInvulnerable;
        if (invulnWasActive && !active)
        {
            DebugLogger.Log("[PlayerHealth] Неуязвимость закончилась.");
            if (shieldVisual != null) shieldVisual.SetActive(false);
        }
        invulnWasActive = active;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        if (IsInvulnerable)
        {
            DebugLogger.Log($"[PlayerHealth] Щит поглотил урон: {damage}! HP без изменений: {currentHealth}/{MaxHealth}");
            return;
        }

        currentHealth -= damage;
        DebugLogger.Log($"[PlayerHealth] Получен урон: {damage}. HP: {currentHealth}/{MaxHealth}");

        // --- Juice: вес удара ---
        CameraShake.Instance.Shake(damageShake, damageShakeDuration);
        HitStop.Instance.Freeze(hitStopDuration);
        DamageFlash.Instance.Flash();
        AudioManager.Instance.PlayDamage();

        if (currentHealth <= 0) Die();
    }

    /// <summary>Лечение (используется HealingShrine).</summary>
    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(currentHealth + amount, MaxHealth);
        DebugLogger.Log($"[PlayerHealth] Исцеление: +{amount}. HP: {currentHealth}/{MaxHealth}");
    }

    /// <summary>Неуязвимость на duration секунд (вызывает ShieldPickup).</summary>
    public void SetInvulnerable(float duration)
    {
        invulnerableUntil = Time.time + duration;
        DebugLogger.Log($"[PlayerHealth] НЕУЯЗВИМОСТЬ активна на {duration} сек!");
        if (shieldVisual != null) shieldVisual.SetActive(true);
    }

    /// <summary>Мгновенная смерть (независимо от текущего HP).</summary>
    public void Kill()
    {
        if (isDead) return;
        DebugLogger.Log("[PlayerHealth] Мгновенная смерть (Kill).");
        Die();
    }

    private void Die()
    {
        HitStop.Instance.Cancel();      // ← НОВОЕ: отменяем хит-стоп, его восстановление нам не нужно
        currentHealth = 0;
        isDead = true;
        DebugLogger.Log("=== ПОРАЖЕНИЕ === HP достигло нуля. Игра остановлена.");
        Time.timeScale = 0f;
        OnDeath?.Invoke();
    }
}