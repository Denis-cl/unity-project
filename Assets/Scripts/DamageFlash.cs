using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Красная вспышка по экрану при уроне.</summary>
public class DamageFlash : MonoBehaviour
{
    public static DamageFlash Instance { get; private set; }
    [SerializeField] private Image image;
    [SerializeField, Range(0f, 1f)] private float maxAlpha = 0.35f;
    [SerializeField] private float fadeTime = 0.15f;

    private void Awake() => Instance = this;

    public void Flash()
    {
        StopAllCoroutines();
        StartCoroutine(Fade());
    }

    private IEnumerator Fade()
    {
        Color c = image.color;
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.unscaledDeltaTime;
            c.a = Mathf.Lerp(maxAlpha, 0f, t / fadeTime);
            image.color = c;
            yield return null;
        }
        c.a = 0f; image.color = c;
    }
}