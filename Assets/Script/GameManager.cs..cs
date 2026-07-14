using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameplayCanvas;
    public GameObject finishCanvas;
    public GameObject gameOverCanvas;   // drag "Canvas GameOver" ke sini

    public TMP_Text scoreText;
    public TMP_Text coinText;
    public TMP_Text enemyText;

    [Header("Audio")]
    public AudioSource bgmSource;       // drag AudioSource dari "BGM Player"
    public AudioSource sfxSource;       // AudioSource baru khusus SFX
    public AudioClip winSound;
    public AudioClip gameOverSound;

    [Header("Gameplay SFX")]

    [Header("Level Info")]
    public int currentLevelIndex = 1; // isi 1 di scene Level1, isi 2 di scene Level2, dst
    public AudioClip shootSound;
    public AudioClip coinPickupSound;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        gameplayCanvas.SetActive(true);
        finishCanvas.SetActive(false);

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(false);
    }

    public void FinishGame()
    {

        gameplayCanvas.SetActive(false);
        finishCanvas.SetActive(true);

        int coin = CoinManager.Instance.totalCoins;
        int enemy = EnemyManager.Instance.totalKills;

        int score = (coin * 10) + (enemy * 20);

        scoreText.text = score.ToString();
        coinText.text = coin.ToString();
        enemyText.text = enemy.ToString();

        Time.timeScale = 0f;

        PlayFinishSound(winSound);

        // ⬇️ Tambahan: catat kalau level ini sudah selesai
        LevelProgress.CompleteLevel(currentLevelIndex);
    }
    public void GameOver()
    {
        gameplayCanvas.SetActive(false);

        if (gameOverCanvas != null)
            gameOverCanvas.SetActive(true);

        Time.timeScale = 0f;

        PlayFinishSound(gameOverSound);
    }

    private void PlayFinishSound(AudioClip clip)
    {
        Debug.Log("PlayFinishSound dipanggil. Clip: " + (clip != null ? clip.name : "NULL")
            + " | sfxSource: " + (sfxSource != null ? "ADA" : "NULL")
            + " | sfxSource.mute: " + (sfxSource != null ? sfxSource.mute.ToString() : "-")
            + " | AudioListener.volume: " + AudioListener.volume
            + " | AudioListener.pause: " + AudioListener.pause);

        if (bgmSource != null)
            bgmSource.Stop();

        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }

    // Method generik buat semua SFX gameplay (tembak, pickup coin, dll)
    public void PlaySFX(AudioClip clip)
    {
        Debug.Log("PlaySFX dipanggil. Clip: " + (clip != null ? clip.name : "NULL")
            + " | sfxSource: " + (sfxSource != null ? "ADA" : "NULL"));

        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }

    // Shortcut khusus biar gampang dipanggil dari script lain
    public void PlayShootSound()
    {
        PlaySFX(shootSound);
    }

    public void PlayCoinSound()
    {
        Debug.Log("PlayCoinSound dipanggil. coinPickupSound: " + (coinPickupSound != null ? coinPickupSound.name : "NULL"));
        PlaySFX(coinPickupSound);
    }
}