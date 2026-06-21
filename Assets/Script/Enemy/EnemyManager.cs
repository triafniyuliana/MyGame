using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;
    public int totalKills = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddKill(int amount)
    {
        totalKills += amount;
        EnemyUI.Instance.UpdateUI(totalKills);
    }
}