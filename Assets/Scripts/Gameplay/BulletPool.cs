using System.Collections.Generic;
using UnityEngine;

namespace DemoGame.Gameplay
{
    /// <summary>
    /// Object Pooling cho Prefab cầu lửa (Fireball.prefab) giúp hạn chế Instantiate/Destroy liên tục.
    /// Đáp ứng mục nâng cao trong Phần B.
    /// </summary>
    public class BulletPool : MonoBehaviour
    {
        public static BulletPool Instance { get; private set; }

        [SerializeField] private FireballProjectile fireballPrefab;
        [SerializeField] private int initialPoolSize = 16;

        private readonly Queue<FireballProjectile> pool = new Queue<FireballProjectile>();

        private void Awake()
        {
            Instance = this;
            PrewarmPool();
        }

        /// <summary>
        /// Tạo sẵn một số lượng đạn trong Pool ở trạng thái tắt.
        /// </summary>
        private void PrewarmPool()
        {
            if (fireballPrefab == null) return;
            for (int i = 0; i < initialPoolSize; i++)
            {
                FireballProjectile bullet = Instantiate(fireballPrefab, transform);
                bullet.gameObject.SetActive(false);
                pool.Enqueue(bullet);
            }
        }

        /// <summary>
        /// Lấy đạn từ Pool (nếu hết mới tạo thêm) và phóng đi.
        /// </summary>
        public FireballProjectile SpawnBullet(Vector3 position, Vector2 direction, float speed)
        {
            FireballProjectile bullet = pool.Count > 0
                ? pool.Dequeue()
                : Instantiate(fireballPrefab, transform);

            bullet.Launch(position, direction, speed);
            return bullet;
        }

        /// <summary>
        /// Nhận đạn trả về Pool để tái sử dụng cho lần bắn tiếp theo.
        /// </summary>
        public void ReleaseBullet(FireballProjectile bullet)
        {
            if (bullet == null) return;
            bullet.gameObject.SetActive(false);
            pool.Enqueue(bullet);
        }
    }
}
