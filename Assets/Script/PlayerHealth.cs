using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;

    [Header("Health Settings")]
    public int maxHealth = 100;

    private int currentHealth;

    [Header("UI")]
    public Slider healthSlider;       // drag GameObject "Healt" ke sini
    public TMP_Text healthText;       // opsional, boleh dikosongkan kalau tidak dipakai lagi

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

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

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
        Debug.Log("Update UI, currentHealth: " + currentHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
        else
        {
            Debug.LogError("Health Slider NULL - belum di-assign di Inspector");
        }

        if (healthText != null)
        {
            healthText.text = currentHealth.ToString();
        }
    }

private void Die()
{
    Debug.Log("Game Over");

    if (GameManager.Instance != null)
    {
        GameManager.Instance.GameOver();
    }
    else
    {
        Debug.LogError("GameManager.Instance NULL - tidak bisa trigger Game Over");
    }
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