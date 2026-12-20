using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

/// <summary>
/// Меню поражения. Показывает счёт/рекорд и топ-3, прячет HUD-счёт,
/// по смерти СОХРАНЯЕТ забег через SaveManager.
/// Juice: тряска + плавное появление панели (масштаб 0.92→1, альфа 0→1)
/// + фанфара при новом рекорде.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject hudScore;      // ScoreText в HUD — прячем
    [SerializeField] private TMP_Text resultText;      // "Золото: X / Рекорд: Y"
    [SerializeField] private TMP_Text topText;         // Топ-3

    [Header("Juice")]
    [SerializeField] private CanvasGroup panelGroup;   // CanvasGroup на GameOverPanel
    [SerializeField] private float panelDuration = 0.25f;
    [SerializeField] private float gameOverShake = 0.4f;
    [SerializeField] private float gameOverShakeDuration = 0.35f;

    private void Awake()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void Start()
    {
        if (playerHealth != null) playerHealth.OnDeath += Show;
    }

    private void OnDestroy()
    {
        if (playerHealth != null) playerHealth.OnDeath -= Show;
    }

    private void Show()
    {
        if (hudScore != null) hudScore.SetActive(false);

        int score = Collectible.TotalScore;
        bool newRecord = score > 0 && score >= SaveManager.Instance.HighScore;

        // 1) СНАЧАЛА сохраняем забег — таблица обновляется немедленно
        SaveManager.Instance.SaveRun(score);

        // 2) Juice: тряска и плавное появление панели
        CameraShake.Instance.Shake(gameOverShake, gameOverShakeDuration);
        StartCoroutine(ShowPanel());

        // 3) Тексты (панель уже с обновлёнными данными)
        if (resultText != null)
        {
            resultText.text = $"Золото: {score}   Рекорд: {SaveManager.Instance.HighScore}";
            if (newRecord) resultText.text += "   — НОВЫЙ РЕКОРД!";
        }
        if (topText != null)
            topText.text = SaveManager.Instance.GetTopText();

        if (newRecord) AudioManager.Instance.PlayRecord();

        DebugLogger.Log("[GameOverUI] Показано меню поражения.");
    }

    /// <summary>Панель «выезжает»: масштаб 0.92→1, альфа 0→1.</summary>
    private IEnumerator ShowPanel()
    {
        gameOverPanel.SetActive(true);
        panelGroup.alpha = 0f;
        gameOverPanel.transform.localScale = Vector3.one * 0.92f;
        float t = 0f;
        while (t < panelDuration)
        {
            t += Time.unscaledDeltaTime;
            float k = t / panelDuration;
            panelGroup.alpha = k;
            gameOverPanel.transform.localScale = Vector3.one * Mathf.Lerp(0.92f, 1f, k);
            yield return null;
        }
        panelGroup.alpha = 1f;
    }

    /// <summary>Кнопка «Сбросить прогресс».</summary>
    public void ResetProgressClick()
    {
        SaveManager.Instance.ResetProgress();
        if (resultText != null)
            resultText.text = $"Золото: {Collectible.TotalScore}   Рекорд: {SaveManager.Instance.HighScore}";
        if (topText != null)
            topText.text = SaveManager.Instance.GetTopText();
        DebugLogger.Log("[GameOverUI] Прогресс сброшен игроком.");
    }

    /// <summary>Кнопка «Начать заново».</summary>
    public void Restart()
    {
        MainMenuUI.skipMenuOnce = true;   // после загрузки сцены меню НЕ показывать
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>Кнопка «В главное меню».</summary>
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}