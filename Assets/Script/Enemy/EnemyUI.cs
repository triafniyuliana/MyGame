using UnityEngine;
using TMPro;

public class EnemyUI : MonoBehaviour
{
    public static EnemyUI Instance;
    [SerializeField] private TextMeshProUGUI enemyText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Tampilkan 0 di awal, sebelum ada musuh yang terbunuh
        enemyText.text = "0";
    }

    public void UpdateUI(int amount)
    {
        enemyText.text = amount.ToString();
    }
}