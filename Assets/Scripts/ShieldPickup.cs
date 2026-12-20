using UnityEngine;

/// <summary>
/// Подбираемый щит. Пульсирует (заметность), при касании игрока даёт
/// неуязвимость на invulnerabilityDuration секунд и исчезает.
/// Juice: магический звук подъёма.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class ShieldPickup : MonoBehaviour
{
    [SerializeField] private float invulnerabilityDuration = 5f;
    [SerializeField] private float pulseSpeed = 4f;
    [SerializeField] private float pulseAmount = 0.15f;

    private Vector3 baseScale;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        baseScale = transform.localScale;
    }

    private void Update()
    {
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
        transform.localScale = baseScale * pulse;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var health = other.GetComponent<PlayerHealth>();
        if (health != null)
        {
            health.SetInvulnerable(invulnerabilityDuration);
            AudioManager.Instance.PlayShield();
            DebugLogger.Log($"[ShieldPickup] Щит подобран! Неуязвимость на {invulnerabilityDuration} сек.");
        }

        Destroy(gameObject);
    }
}