using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// Всплывающий текст («+10»): поднимается вверх и гаснет, самоуничтожается.
/// </summary>
public class FloatingText : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private float riseSpeed = 1f;
    [SerializeField] private float lifeTime = 0.8f;

    public void Init(string text)
    {
        label.text = text;
        StartCoroutine(Animate());
    }

    private IEnumerator Animate()
    {
        float t = 0f;
        while (t < lifeTime)
        {
            t += Time.deltaTime;
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;
            canvasGroup.alpha = 1f - t / lifeTime;
            yield return null;
        }
        Destroy(gameObject);
    }
}