using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// HUD: золото + рекорд. Число золота ДОГОНЯЕТ реальное значение за
/// countDuration сек (Lerp) — мгновенные скачки запрещены.
/// </summary>
public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private float countDuration = 0.15f;

    private int displayed;
    private int target;
    private Coroutine anim;

    private void OnEnable() { Collectible.OnScoreChanged += OnScore; }
    private void OnDisable() { Collectible.OnScoreChanged -= OnScore; }

    private void Start()
    {
        displayed = target = Collectible.TotalScore;
        Refresh();
    }

    private void OnScore(int score)
    {
        target = score;
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(CountTo());
    }

    private IEnumerator CountTo()
    {
        int from = displayed;
        float t = 0f;
        while (t < countDuration)
        {
            t += Time.unscaledDeltaTime;
            displayed = Mathf.RoundToInt(Mathf.Lerp(from, target, t / countDuration));
            Refresh();
            yield return null;
        }
        displayed = target;
        Refresh();
    }

    private void Refresh()
    {
        int record = SaveManager.Instance != null ? SaveManager.Instance.HighScore : 0;
        scoreText.text = $"Золото: {displayed}   Рекорд: {record}";
    }
}