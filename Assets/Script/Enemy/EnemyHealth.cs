using UnityEngine;
using TMPro;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;
    private int currentHealth;

    [Header("UI Nyawa (Auto-Generated)")]
    [SerializeField] private Vector3 healthBarOffset = new Vector3(0, 2.2f, 0);
    [SerializeField] private float canvasScale = 0.01f;
    [SerializeField] private int fontSize = 28;
    [SerializeField] private Color textColor = Color.white;

    private TMP_Text healthText;
    private Transform healthBarTransform;
    private Camera mainCam;

    private void Start()
    {
        currentHealth = maxHealth;
        mainCam = Camera.main;
        CreateHealthUI();
        UpdateHealthText();
    }

    private void CreateHealthUI()
    {
        // 1. Buat Canvas sebagai CHILD enemy (posisi otomatis ikut enemy)
        GameObject canvasGO = new GameObject("HealthCanvas");
        canvasGO.transform.SetParent(transform);
        canvasGO.transform.localPosition = healthBarOffset;
        canvasGO.transform.localScale = Vector3.one * canvasScale;

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;

        RectTransform canvasRect = canvasGO.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(200, 50);

        healthBarTransform = canvasGO.transform;

        // 2. Buat Text (TMP)
        GameObject textGO = new GameObject("HealthText");
        textGO.transform.SetParent(canvasGO.transform);
        textGO.transform.localPosition = Vector3.zero;
        textGO.transform.localRotation = Quaternion.identity;
        textGO.transform.localScale = Vector3.one;

        RectTransform textRect = textGO.AddComponent<RectTransform>();
        textRect.sizeDelta = new Vector2(200, 50);
        textRect.anchoredPosition = Vector2.zero;

        healthText = textGO.AddComponent<TextMeshProUGUI>();
        healthText.alignment = TextAlignmentOptions.Center;
        healthText.fontSize = fontSize;
        healthText.color = textColor;
    }

    private void LateUpdate()
    {
        if (healthBarTransform != null && mainCam != null)
        {
            // Posisi otomatis ikut enemy (karena child),
            // tapi rotasi di-override manual tiap frame ke rotasi kamera
            // supaya tidak flip walau rotasi/scale enemy aneh
            healthBarTransform.rotation = mainCam.transform.rotation;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(gameObject.name + " HP: " + currentHealth);
        UpdateHealthText();

        if (currentHealth <= 0)
        {
            EnemyManager.Instance.AddKill(1);
            Destroy(gameObject);
        }
    }

    private void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = currentHealth + " / " + maxHealth;
        }
    }
}