using UnityEngine;
using UnityEngine.UI;

namespace DemoGame.Gameplay
{
    /// <summary>
    /// Điều khiển quái vật (Enemy gốc và Prefab Variant EnemyFast).
    /// Sở hữu thanh máu World Space Canvas gắn ngay trên đầu (Phần B - Nâng cao).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class EnemyController : MonoBehaviour
    {
        [Header("Thuộc tính quái (Override khác nhau ở Prefab Variant EnemyFast)")]
        [SerializeField] private float moveSpeed = 2.2f;
        [SerializeField] private int maxHealth = 30;
        [SerializeField] private int contactDamage = 15;
        [SerializeField] private int scoreValue = 25;

        [Header("World Space Health Bar (Phần B)")]
        [SerializeField] private Image healthBarFill;

        private int currentHealth;
        private Transform playerTarget;
        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            currentHealth = maxHealth;
            UpdateHealthBar();
        }

        private void Start()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null)
            {
                playerTarget = player.transform;
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsPaused)
                return;

            if (playerTarget == null)
                return;

            Vector3 dir = (playerTarget.position - transform.position);
            dir.z = 0f;
            float dist = dir.magnitude;

            if (dist > 0.1f)
            {
                Vector3 moveDir = dir / dist;
                transform.position += moveDir * moveSpeed * Time.deltaTime;
                spriteRenderer.flipX = moveDir.x < 0f;
            }

            // Gây sát thương khi áp sát người chơi
            if (dist < 0.72f)
            {
                PlayerController pc = playerTarget.GetComponent<PlayerController>();
                if (pc != null)
                {
                    pc.TakeDamage(contactDamage);
                }
            }
        }

        /// <summary>
        /// Nhận sát thương từ cầu lửa của Player và cập nhật thanh máu World Space.
        /// </summary>
        public void TakeDamage(int damage)
        {
            currentHealth -= damage;
            UpdateHealthBar();

            if (currentHealth <= 0)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(scoreValue);
                }
                Destroy(gameObject);
            }
        }

        private void UpdateHealthBar()
        {
            if (healthBarFill != null)
            {
                healthBarFill.fillAmount = Mathf.Clamp01((float)currentHealth / Mathf.Max(1, maxHealth));
            }
        }
    }
}
