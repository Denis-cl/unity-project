using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Сочность кнопок: сжатие scale 1→0.95→1 за punchDuration сек + клик-звук.
/// Вешается рядом с компонентом Button на каждую кнопку.
///
/// Устойчивость к порядку событий: если клик ВЫКЛЮЧИЛ объект (например,
/// StartGame гасит меню, а кнопка — его дочерний элемент), корутина
/// сжатия не запускается — звук щелчка звучит в любом случае.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonJuice : MonoBehaviour
{
    [SerializeField] private RectTransform rect;
    [SerializeField, Range(0.5f, 0.99f)] private float punchScale = 0.95f;
    [SerializeField] private float punchDuration = 0.1f;

    private void Awake()
    {
        if (rect == null) rect = GetComponent<RectTransform>();
        GetComponent<Button>().onClick.AddListener(OnClicked);
    }

    private void OnClicked()
    {
        AudioManager.Instance.PlayClick();      // звук — всегда

        if (!isActiveAndEnabled) return;        // объект уже выключен (меню закрылось) — без анимации

        StopAllCoroutines();
        StartCoroutine(Punch());
    }

    private IEnumerator Punch()
    {
        float half = punchDuration / 2f;
        yield return ScaleTo(punchScale, half);
        yield return ScaleTo(1f, half);
    }

    private IEnumerator ScaleTo(float target, float dur)
    {
        Vector3 from = rect.localScale;
        Vector3 to = Vector3.one * target;
        float t = 0f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;   // работает даже на паузе меню
            rect.localScale = Vector3.Lerp(from, to, t / dur);
            yield return null;
        }
        rect.localScale = to;
    }
}