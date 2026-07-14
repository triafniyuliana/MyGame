using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Panel Reference")]
    public GameObject mainMenuPanel;   // drag GameObject "MainMenu"
    public GameObject settingPanel;    // drag GameObject "Setting"

    public void PlayGame()
    {
        SceneManager.LoadScene("GameFPS");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    // Dipanggil dari Button Setting
    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingPanel.SetActive(true);
    }
}