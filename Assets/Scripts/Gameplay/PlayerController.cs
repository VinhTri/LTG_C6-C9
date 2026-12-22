using UnityEngine;
using DemoGame.Data;

namespace DemoGame.Gameplay
{
    /// <summary>
    /// Điều khiển nhân vật Player: di chuyển, lật Sprite, chuyển trạng thái Animator (A4),
    /// bắn cầu lửa qua Object Pooling (Phần B) và nhận Animation Event bước chân (Phần B).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(AudioSource))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Cấu hình từ ScriptableObject")]
        [SerializeField] private GameConfigSO gameConfig;

        [Header("Âm thanh")]
        [SerializeField] private AudioClip footstepClip;
        [SerializeField] private AudioClip shootClip;
        [SerializeField] private AudioClip hurtClip;

        [Header("Trạng thái hiện tại")]
        [SerializeField] private int currentHealth = 100;
        [SerializeField] private float invulnerableDuration = 0.6f;

        private SpriteRenderer spriteRenderer;
        private Animator animator;
        private AudioSource audioSource;

        private Vector2 lastMoveDirection = Vector2.right;
        private float fireTimer;
        private float invulnerableTimer;

        // Hash các Parameter của Animator Controller để tối ưu hiệu năng
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int HurtHash = Animator.StringToHash("Hurt");

        public int CurrentHealth => currentHealth;
        public int MaxHealth => gameConfig != null ? gameConfig.playerMaxHealth : 100;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            animator = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();
            currentHealth = MaxHealth;
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsPaused)
                return;

            HandleMovement();
            HandleShooting();
            HandleInvulnerabilityFlash();
        }

        /// <summary>
        /// Đọc input WASD/Mũi tên, di chuyển nhân vật và cập nhật Parameter cho Animator (Yêu cầu A4).
        /// </summary>
        private void HandleMovement()
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");
            Vector2 moveInput = new Vector2(moveX, moveY);

            if (moveInput.sqrMagnitude > 1f)
                moveInput.Normalize();

            float moveSpeed = gameConfig != null ? gameConfig.playerMoveSpeed : 5.5f;
            Vector3 nextPos = transform.position + (Vector3)(moveInput * moveSpeed * Time.deltaTime);

            // Giới hạn nhân vật trong vùng đấu trường
            float halfW = gameConfig != null ? gameConfig.arenaHalfWidth : 8.0f;
            float halfH = gameConfig != null ? gameConfig.arenaHalfHeight : 4.2f;
            nextPos.x = Mathf.Clamp(nextPos.x, -halfW, halfW);
            nextPos.y = Mathf.Clamp(nextPos.y, -halfH, halfH);
            transform.position = nextPos;

            // Lật hướng Sprite theo trục X
            if (moveInput.x < -0.01f) spriteRenderer.flipX = true;
            else if (moveInput.x > 0.01f) spriteRenderer.flipX = false;

            if (moveInput.sqrMagnitude > 0.01f)
            {
                lastMoveDirection = moveInput.normalized;
            }

            // Cập nhật Animator Parameter (Float & Bool) để chuyển giữa Idle và Run
            float speedValue = moveInput.magnitude;
            animator.SetFloat(SpeedHash, speedValue);
            animator.SetBool(IsMovingHash, speedValue > 0.1f);
        }

        /// <summary>
        /// Bắn cầu lửa bằng Space hoặc chuột trái thông qua Object Pooling,
        /// tự động nhắm thẳng vào con quái (Enemy) gần nhân vật nhất.
        /// </summary>
        private void HandleShooting()
        {
            fireTimer -= Time.deltaTime;
            bool wantsFire = Input.GetKey(KeyCode.Space) || Input.GetMouseButton(0);
            if (!wantsFire || fireTimer > 0f)
                return;

            // Tránh bắn khi đang nhấn vào nút UI
            if (Input.GetMouseButton(0) && UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                return;

            Vector3 origin = transform.position + Vector3.up * 0.45f;
            Vector2 fireDir = GetDirectionToNearestEnemy(origin);

            float cooldown = gameConfig != null ? gameConfig.fireCooldown : 0.25f;
            float bulletSpeed = gameConfig != null ? gameConfig.fireballSpeed : 11f;
            fireTimer = cooldown;

            if (BulletPool.Instance != null)
            {
                Vector3 spawnPos = origin + (Vector3)(fireDir * 0.35f);
                BulletPool.Instance.SpawnBullet(spawnPos, fireDir, bulletSpeed);
            }

            if (shootClip != null)
            {
                audioSource.PlayOneShot(shootClip, 0.7f);
            }
        }

        /// <summary>
        /// Tìm hướng từ vị trí bắn tới tâm con quái (Enemy) gần nhất; nếu chưa có quái thì bắn theo hướng di chuyển.
        /// </summary>
        private Vector2 GetDirectionToNearestEnemy(Vector3 origin)
        {
            EnemyController[] enemies = FindObjectsByType<EnemyController>();
            EnemyController nearest = null;
            float minSqrDist = float.MaxValue;

            foreach (EnemyController enemy in enemies)
            {
                if (enemy == null || !enemy.gameObject.activeInHierarchy) continue;
                Vector3 enemyCenter = enemy.transform.position + Vector3.up * 0.4f;
                float sqrDist = (enemyCenter - origin).sqrMagnitude;
                if (sqrDist < minSqrDist)
                {
                    minSqrDist = sqrDist;
                    nearest = enemy;
                }
            }

            if (nearest != null)
            {
                Vector2 toEnemy = (nearest.transform.position + Vector3.up * 0.4f) - origin;
                if (toEnemy.sqrMagnitude > 0.001f)
                {
                    return toEnemy.normalized;
                }
            }

            return lastMoveDirection;
        }

        private void HandleInvulnerabilityFlash()
        {
            if (invulnerableTimer > 0f)
            {
                invulnerableTimer -= Time.deltaTime;
                // Nhấp nháy nhẹ màu đỏ khi vừa bị đánh
                float flash = Mathf.PingPong(Time.time * 20f, 1f);
                spriteRenderer.color = Color.Lerp(Color.white, new Color(1f, 0.4f, 0.4f, 1f), flash);
                if (invulnerableTimer <= 0f)
                {
                    spriteRenderer.color = Color.white;
                }
            }
        }

        /// <summary>
        /// Hàm được gọi tự động bởi Animation Event gắn trên keyframe của clip Player_Run (Phần B - Nâng cao).
        /// </summary>
        public void OnFootstep()
        {
            if (footstepClip != null && audioSource != null)
            {
                audioSource.PlayOneShot(footstepClip, 0.5f);
            }
        }

        /// <summary>
        /// Nhận sát thương từ Enemy, kích hoạt Trigger "Hurt" trên Animator và kiểm tra thua cuộc.
        /// </summary>
        public void TakeDamage(int amount)
        {
            if (invulnerableTimer > 0f || currentHealth <= 0)
                return;

            currentHealth = Mathf.Max(0, currentHealth - amount);
            invulnerableTimer = invulnerableDuration;

            // Gọi SetTrigger trên Animator (A4)
            animator.SetTrigger(HurtHash);

            if (hurtClip != null)
            {
                audioSource.PlayOneShot(hurtClip, 0.85f);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.NotifyHealthChanged(currentHealth, MaxHealth);
                if (currentHealth <= 0)
                {
                    GameManager.Instance.TriggerGameOver();
                }
            }
        }

        /// <summary>
        /// Khôi phục máu khi tải lại file Save JSON.
        /// </summary>
        public void SetHealth(int value)
        {
            currentHealth = Mathf.Clamp(value, 1, MaxHealth);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.NotifyHealthChanged(currentHealth, MaxHealth);
            }
        }
    }
}
