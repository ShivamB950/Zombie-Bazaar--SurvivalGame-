using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyGameObject;
    [SerializeField] private Transform player;
    [SerializeField] private Text waveText;

    private float spawnTimer = 0f;
    private float difficultyTimer = 0f;
    private int currentWaveIndex = 0;

    // Define all waves in one place
    [System.Serializable]
    public struct WaveData
    {
        public int waveNumber;
        public float timeToReach;
        public float spawnInterval;
    }

    [SerializeField]
    private List<WaveData> waves = new List<WaveData>()
    {
        new WaveData { waveNumber = 1, timeToReach = 0f,   spawnInterval = 7f },
        new WaveData { waveNumber = 2, timeToReach = 60f,  spawnInterval = 6f },
        new WaveData { waveNumber = 3, timeToReach = 180f, spawnInterval = 4f },
        new WaveData { waveNumber = 4, timeToReach = 300f, spawnInterval = 3f },
        new WaveData { waveNumber = 5, timeToReach = 480f, spawnInterval = 2f },
        new WaveData { waveNumber = 6, timeToReach = 600f, spawnInterval = 1f }
    };

    private float currentSpawnInterval;

    void Start()
    {
        currentWaveIndex = 0;
        currentSpawnInterval = waves[currentWaveIndex].spawnInterval;
        waveText.text = waves[currentWaveIndex].waveNumber.ToString();
    }

    void Update()
    {
        difficultyTimer += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        UpdateWave();

        if (spawnTimer >= currentSpawnInterval)
        {
            SpawnEnemy();
            spawnTimer = 0f;
        }
    }

    private void UpdateWave()
    {
        // Move to next wave when time is reached
        if (currentWaveIndex < waves.Count - 1 && difficultyTimer >= waves[currentWaveIndex + 1].timeToReach)
        {
            currentWaveIndex++;
            currentSpawnInterval = waves[currentWaveIndex].spawnInterval;
            waveText.text = waves[currentWaveIndex].waveNumber.ToString();

            Debug.Log($"Wave {waves[currentWaveIndex].waveNumber} started! New Spawn Interval: {currentSpawnInterval}");
        }
    }

    private void SpawnEnemy()
    {
        Vector3 spawnPos = new Vector3(Random.Range(-10f, 10f), Random.Range(-10f, 10f), 0f);
        GameObject enemy = Instantiate(enemyGameObject, spawnPos, Quaternion.identity);

        // Assign player to enemy
        var enemyMovement = enemy.GetComponent<EnemyMovement>();
        if (enemyMovement != null)
            enemyMovement.player = player;
    }
}
