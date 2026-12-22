using UnityEngine;

namespace DemoGame.Data
{
    /// <summary>
    /// ScriptableObject lưu cấu hình cân bằng game (chỉ đọc lúc chạy, chỉnh sửa dễ dàng trong Inspector).
    /// Đáp ứng kiến thức ScriptableObject trong Chương 9 - Data Storing.
    /// </summary>
    [CreateAssetMenu(fileName = "DefaultGameConfig", menuName = "DemoGame/Game Config", order = 1)]
    public class GameConfigSO : ScriptableObject
    {
        [Header("Player Settings")]
        public float playerMoveSpeed = 5.5f;
        public int playerMaxHealth = 100;
        public float fireCooldown = 0.25f;
        public float fireballSpeed = 11f;

        [Header("Spawner Settings")]
        public float enemySpawnInterval = 2.2f;
        public float coinSpawnInterval = 3.0f;
        [Range(0f, 1f)]
        public float fastEnemyChance = 0.35f;
        public int maxEnemiesAlive = 12;

        [Header("Scoring & Arena Bounds")]
        public int coinScoreValue = 10;
        public int enemyKillScore = 25;
        public float arenaHalfWidth = 8.0f;
        public float arenaHalfHeight = 4.2f;
    }
}
