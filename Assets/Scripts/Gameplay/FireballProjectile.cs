using UnityEngine;

namespace DemoGame.Gameplay
{
    /// <summary>
    /// Đạn cầu lửa của Player, được tái sử dụng thông qua BulletPool (Object Pooling - Phần B).
    /// </summary>
    public class FireballProjectile : MonoBehaviour
    {
        [SerializeField] private int damage = 15;
        [SerializeField] private float maxLifetime = 1.6f;
        [SerializeField] private float hitRadius = 0.55f;

        private Vector2 direction;
        private float speed;
        private float lifeTimer;

        /// <summary>
        /// Kích hoạt lại viên đạn khi lấy ra từ Object Pool.
        /// </summary>
        public void Launch(Vector3 spawnPos, Vector2 dir, float moveSpeed)
        {
            transform.position = spawnPos;
            direction = dir.normalized;
            speed = moveSpeed;
            lifeTimer = maxLifetime;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsPaused)
                return;

            transform.position += (Vector3)(direction * speed * Time.deltaTime);
            transform.Rotate(0f, 0f, 360f * Time.deltaTime);

            lifeTimer -= Time.deltaTime;
            if (lifeTimer <= 0f)
            {
                ReturnToPool();
                return;
            }

            // Kiểm tra va chạm với Enemy gần nhất
            EnemyController[] enemies = FindObjectsByType<EnemyController>();
            foreach (EnemyController enemy in enemies)
            {
                if (enemy == null) continue;
                Vector2 enemyCenter = (Vector2)enemy.transform.position + Vector2.up * 0.4f;
                if (Vector2.Distance(transform.position, enemyCenter) <= hitRadius)
                {
                    enemy.TakeDamage(damage);
                    ReturnToPool();
                    return;
                }
            }
        }

        /// <summary>
        /// Trả đối tượng về Pool (tắt kích hoạt thay vì Destroy).
        /// </summary>
        private void ReturnToPool()
        {
            if (BulletPool.Instance != null)
            {
                BulletPool.Instance.ReleaseBullet(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
