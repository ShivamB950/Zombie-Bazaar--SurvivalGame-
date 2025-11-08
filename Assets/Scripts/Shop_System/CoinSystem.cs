using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CoinSystem : MonoBehaviour
{
    [SerializeField] private Text playerCoinText;
    [SerializeField] private int playerCoin;

    public int PlayerCoin
    {
        get => playerCoin;
        set
        {
            playerCoin = value;
            UpdateCoinUI(); // Always refresh UI
        }
    }

    private void Start()
    {
        // Subscribe to enemy death event
        WeaponTracerSystem.OnEnemyDestroyed += HandleEnemyDestroyed;

        // Initialize UI at start
        UpdateCoinUI();
    }

    private void OnDestroy()
    {
        // Always unsubscribe to avoid memory leaks
        WeaponTracerSystem.OnEnemyDestroyed -= HandleEnemyDestroyed;
    }

    private void UpdateCoinUI()
    {
        if (playerCoinText != null)
            playerCoinText.text = playerCoin.ToString();
    }

    private void HandleEnemyDestroyed()
    {
        int bonus = 100; // Or Random.Range(41, 81)
        PlayerCoin += bonus; // ✅ use property so UI updates
        Debug.Log($"[EnemyDestroyed] PlayerCoin = {PlayerCoin}");
    }

    //public void LoadPracData(PracGameData pracGameData)
    //{
    //    playerCoin = pracGameData.pracCoinCount;
    //    UpdateCoinUI();
    //}

    //public void SavePracData(ref PracGameData pracGameData)
    //{
    //    pracGameData.pracCoinCount = playerCoin;
    //}

}
