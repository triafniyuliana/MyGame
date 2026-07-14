using UnityEngine;
using TMPro;

public class CoinUI : MonoBehaviour
{
    public static CoinUI Instance;
    [SerializeField] private TextMeshProUGUI coinText;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Tampilkan 0 di awal, sebelum coin manapun diambil
        coinText.text = "0";
    }

    public void UpdateUI(int amount)
    {
        coinText.text = amount.ToString();
    }
}