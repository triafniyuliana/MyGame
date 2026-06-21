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

    public void UpdateUI(int amount)
    {
        enemyText.text = amount.ToString();
    }
}