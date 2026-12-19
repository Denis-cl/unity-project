using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Главное меню. Игра и сцена одна: меню показывается на старте
/// и ставит игру на паузу (timeScale = 0). «СТАРТ» — скрывает меню,
/// возвращает HUD-счётчик и запускает игру. «ВЫХОД» — закрывает приложение.
/// skipMenuOnce — флаг рестарта из панели поражения (новый забег без меню).
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;    // MenuImage (картинка + кнопки-дети)
    [SerializeField] private GameObject hudScore;     // ScoreText в HUD (прячем в меню)
    public static bool skipMenuOnce;

    private void Start()
    {
        if (skipMenuOnce)
        {
            skipMenuOnce = false;
            menuPanel.SetActive(false);
            Time.timeScale = 1f;
            return;
        }

        Time.timeScale = 0f;                  // пауза, пока меню открыто
        menuPanel.SetActive(true);
        if (hudScore != null) hudScore.SetActive(false);   // HUD виден только в игре
    }

    /// <summary>Кнопка СТАРТ.</summary>
    public void StartGame()
    {
        menuPanel.SetActive(false);
        if (hudScore != null) hudScore.SetActive(true);    // вернули HUD
        Time.timeScale = 1f;
    }

    /// <summary>Кнопка ВЫХОД.</summary>
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // в редакторе — стоп Play
#else
        Application.Quit();
#endif
    }
}