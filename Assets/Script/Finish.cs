using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    public string nextSceneName = "GameFPS 2";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Panggil GameManager buat munculin Canvas Finish dulu
            if (GameManager.Instance != null)
            {
                GameManager.Instance.FinishGame();
            }
        }
    }

    // Fungsi ini yang dipanggil dari Button "Next Level" di Canvas Finish
    public void GoToNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }
}