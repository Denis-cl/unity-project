using System.Collections;
using UnityEngine;

/// <summary>
/// Кратковременная заморозка времени (вес удара). Только критические события.
/// Безопасен при повторных вызовах: хранит исходный timeScale и корректно
/// перезапускается (старый баг: двойной Freeze навсегда оставлял timeScale = 0).
/// </summary>
public class HitStop : MonoBehaviour
{
    /// <summary>Отменить заморозку БЕЗ восстановления timeScale.
    /// Вызывает смерть игрока: пауза поражения важнее hit-stop.</summary>
    public void Cancel()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        frozen = false;
    }
    public static HitStop Instance { get; private set; }

    private Coroutine routine;
    private float prevScale;
    private bool frozen;

    private void Awake() => Instance = this;

    public void Freeze(float duration)
    {
        if (frozen)
        {
            if (routine != null) StopCoroutine(routine);   // перезапуск, prevScale НЕ трогаем
        }
        else
        {
            prevScale = Time.timeScale;                    // запоминаем ТОЛЬКО при первом заморозке
            frozen = true;
        }

        routine = StartCoroutine(FreezeRoutine(duration));
    }

    private IEnumerator FreezeRoutine(float duration)
    {
        Time.timeScale = 0f;

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        Time.timeScale = prevScale;
        frozen = false;
        routine = null;
    }
}