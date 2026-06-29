using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;

    [Header("Health Settings")]
    public int maxHealth = 100;

    private int currentHealth;

    [Header("UI")]
    public TMP_Text healthText;

    [Header("Game Over")]
    public GameObject gameplayCanvas;
    public GameObject gameOverCanvas;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();

        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(false);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateUI();
    }

    public void SetHealth(int value)
    {
        currentHealth = Mathf.Clamp(value, 0, maxHealth);
        UpdateUI();
    }
    private void UpdateUI()
    {
        Debug.Log("Update UI");

        if (healthText != null)
        {
            healthText.text = currentHealth.ToString();
        }
        else
        {
            Debug.LogError("Health Text NULL");
        }
    }

    private void Die()
    {
        Debug.Log("Game Over");

        if (gameplayCanvas != null)
        {
            gameplayCanvas.SetActive(false);
        }

        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}