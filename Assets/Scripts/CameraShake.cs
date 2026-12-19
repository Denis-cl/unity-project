using UnityEngine;

/// <summary>
/// Тряска камеры с затуханием. Работает в LateUpdate ПОСЛЕ CameraFollow
/// (порядок задаётся в Script Execution Order) — добавляет смещение к
/// позиции, которую установил CameraFollow. Не накапливается.
/// </summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [SerializeField] private float globalMultiplier = 1f;

    private float intensity, remaining, total;

    private void Awake() => Instance = this;

    public void Shake(float amp, float dur)
    {
        intensity = amp * globalMultiplier;
        remaining = total = Mathf.Max(0.01f, dur);
    }

    private void LateUpdate()
    {
        if (remaining <= 0f) return;
        remaining -= Time.unscaledDeltaTime;
        float k = Mathf.Clamp01(remaining / total);
        transform.position += (Vector3)(Random.insideUnitCircle * intensity * k);
    }
}
