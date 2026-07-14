using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private float pickupRadius = 2f;

    private Transform player;

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
        {
            Debug.Log("Player tidak ditemukan! Cek tag Player");
            return;
        }
        player = playerObj.transform;
        Debug.Log("CoinPickup ready: " + gameObject.name);
    }

    private void Update()
    {
        if (player == null) return;

        Vector3 coinPos = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 playerPos = new Vector3(player.position.x, 0f, player.position.z);
        float distance = Vector3.Distance(coinPos, playerPos);

        if (distance <= pickupRadius)
        {
            Debug.Log("Coin picked up!");
            if (CoinManager.Instance == null)
            {
                Debug.Log("CoinManager tidak ditemukan!");
                return;
            }
            CoinManager.Instance.AddCoin(1);

            // Mainkan suara pickup coin
            if (GameManager.Instance != null)
            {
                GameManager.Instance.PlayCoinSound();
            }

            Destroy(gameObject);
        }
    }
}