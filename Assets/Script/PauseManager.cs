using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    [Header("Reference Panel Pause")]
    public GameObject canvasPause;   // drag "CanvasPause" ke sini

    public bool IsPaused { get; private set; } = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Pastikan panel pause tersembunyi di awal game
        if (canvasPause != null)
            canvasPause.SetActive(false);
    }

    // Dipanggil dari tombol BtnPause (OnClick)
    public void PauseGame()
    {
        Time.timeScale = 0f;
        if (canvasPause != null)
            canvasPause.SetActive(true);
        IsPaused = true;
    }

    // Dipanggil dari tombol BtnContinue (OnClick)
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        if (canvasPause != null)
            canvasPause.SetActive(false);
        IsPaused = false;
    }

    // Dipanggil dari tombol BtnExit (OnClick)
    public void ExitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MyMenu"); // ganti sesuai nama scene di project kamu
    }
}