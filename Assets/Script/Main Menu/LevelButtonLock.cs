using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelButtonLock : MonoBehaviour
{
    [SerializeField] private int levelIndex;       // 1 untuk tombol Level 1, 2 untuk tombol Level 2
    [SerializeField] private string sceneName;     // isi: "GameFPS" untuk Level 1, "GameFPS 2" untuk Level 2
    [SerializeField] private GameObject lockIcon;  // opsional: gambar gembok di atas tombol

    private Button btn;

    void Awake()
    {
        btn = GetComponent<Button>();
        btn.onClick.AddListener(OnLevelButtonClicked);
    }

    void OnEnable()
    {
        RefreshLockState();
    }

    private void RefreshLockState()
    {
        bool unlocked = LevelProgress.IsUnlocked(levelIndex);
        btn.interactable = unlocked;
        if (lockIcon != null) lockIcon.SetActive(!unlocked);
    }

    private void OnLevelButtonClicked()
    {
        if (!LevelProgress.IsUnlocked(levelIndex)) return; // jaga-jaga
        SceneManager.LoadScene(sceneName);
    }
}