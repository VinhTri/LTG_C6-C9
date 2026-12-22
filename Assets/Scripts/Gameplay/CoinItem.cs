using UnityEngine;

namespace DemoGame.Gameplay
{
    /// <summary>
    /// Vật phẩm xu vàng (Coin Prefab) có animation nhấp nhô/đổi màu tạo bằng Record mode (A3).
    /// </summary>
    public class CoinItem : MonoBehaviour
    {
        [SerializeField] private string itemName = "GoldCoin";
        [SerializeField] private int scoreBonus = 10;
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private float pickupRadius = 0.85f;

        private Transform playerTransform;

        private void Start()
        {
            PlayerController player = FindAnyObjectByType<PlayerController>();
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsPaused)
                return;

            if (playerTransform == null)
                return;

            float dist = Vector2.Distance(transform.position, playerTransform.position + Vector3.up * 0.35f);
            if (dist <= pickupRadius)
            {
                Collect();
            }
        }

        /// <summary>
        /// Thu thập xu: cộng điểm, ghi nhận vào danh sách vật phẩm (SaveData) và hủy đối tượng.
        /// </summary>
        private void Collect()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CollectItem(itemName, scoreBonus);
            }

            if (pickupClip != null)
            {
                AudioSource.PlayClipAtPoint(pickupClip, transform.position, 0.75f);
            }

            Destroy(gameObject);
        }
    }
}
