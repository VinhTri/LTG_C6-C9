using UnityEngine;
using DemoGame.Data;

namespace DemoGame.Gameplay
{
    /// <summary>
    /// Sinh đối tượng Enemy, Prefab Variant EnemyFast và Coin lúc chạy bằng Instantiate.
    /// Đáp ứng yêu cầu A7 và A8 (Chương 8 - Prefabs).
    /// </summary>
    public class Spawner : MonoBehaviour
    {
        [Header("Cấu hình từ ScriptableObject")]
        [SerializeField] private GameConfigSO gameConfig;

        [Header("Các Prefab cần sinh lúc chạy (A7 & A8)")]
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private GameObject enemyFastPrefab; // Prefab Variant của Enemy
        [SerializeField] private GameObject coinPrefab;

        private float enemyTimer;
        private float coinTimer;

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsPaused)
                return;

            float enemyInterval = gameConfig != null ? gameConfig.enemySpawnInterval : 2.2f;
            float coinInterval = gameConfig != null ? gameConfig.coinSpawnInterval : 3.0f;

            enemyTimer += Time.deltaTime;
            if (enemyTimer >= enemyInterval)
            {
                enemyTimer = 0f;
                SpawnEnemy();
            }

            coinTimer += Time.deltaTime;
            if (coinTimer >= coinInterval)
            {
                coinTimer = 0f;
                SpawnCoin();
            }
        }

        /// <summary>
        /// Sinh Enemy gốc hoặc Prefab Variant EnemyFast ở rìa đấu trường bằng Instantiate(prefab, position, rotation).
        /// </summary>
        private void SpawnEnemy()
        {
            if (enemyPrefab == null) return;

            int maxAlive = gameConfig != null ? gameConfig.maxEnemiesAlive : 12;
            if (FindObjectsByType<EnemyController>().Length >= maxAlive)
                return;

            float fastChance = gameConfig != null ? gameConfig.fastEnemyChance : 0.35f;
            GameObject chosenPrefab = (enemyFastPrefab != null && Random.value < fastChance)
                ? enemyFastPrefab
                : enemyPrefab;

            Vector3 spawnPos = GetRandomEdgePosition();
            Instantiate(chosenPrefab, spawnPos, Quaternion.identity);
        }

        /// <summary>
        /// Sinh xu vàng (Coin Prefab) ở vị trí ngẫu nhiên trong đấu trường.
        /// </summary>
        private void SpawnCoin()
        {
            if (coinPrefab == null) return;
            if (FindObjectsByType<CoinItem>().Length >= 8)
                return;

            float halfW = gameConfig != null ? gameConfig.arenaHalfWidth - 1.0f : 7.0f;
            float halfH = gameConfig != null ? gameConfig.arenaHalfHeight - 0.8f : 3.4f;
            Vector3 spawnPos = new Vector3(Random.Range(-halfW, halfW), Random.Range(-halfH, halfH), 0f);
            Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }

        private Vector3 GetRandomEdgePosition()
        {
            float halfW = gameConfig != null ? gameConfig.arenaHalfWidth : 8.0f;
            float halfH = gameConfig != null ? gameConfig.arenaHalfHeight : 4.2f;
            int side = Random.Range(0, 4);
            switch (side)
            {
                case 0: return new Vector3(-halfW, Random.Range(-halfH, halfH), 0f);
                case 1: return new Vector3(halfW, Random.Range(-halfH, halfH), 0f);
                case 2: return new Vector3(Random.Range(-halfW, halfW), halfH, 0f);
                default: return new Vector3(Random.Range(-halfW, halfW), -halfH, 0f);
            }
        }
    }
}
