using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject gameplayCanvas;
    public GameObject finishCanvas;

    public TMP_Text scoreText;
    public TMP_Text coinText;
    public TMP_Text enemyText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        gameplayCanvas.SetActive(true);
        finishCanvas.SetActive(false);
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
    }
}