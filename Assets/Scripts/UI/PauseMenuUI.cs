using UnityEngine;
using UnityEngine.UI;
using DemoGame.Gameplay;

namespace DemoGame.UI
{
    /// <summary>
    /// Bảng Pause trong màn chơi với các nút Continue, Save, Load và Main Menu (Yêu cầu A6 & A10).
    /// </summary>
    public class PauseMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button loadButton;
        [SerializeField] private Button mainMenuButton;

        private void Awake()
        {
            // Gắn sự kiện bằng code onClick.AddListener (A6)
            if (resumeButton != null) resumeButton.onClick.AddListener(OnResumeClicked);
            if (saveButton != null) saveButton.onClick.AddListener(OnSaveClicked);
            if (loadButton != null) loadButton.onClick.AddListener(OnLoadClicked);
            if (mainMenuButton != null) mainMenuButton.onClick.AddListener(OnMainMenuClicked);

            SetVisible(false);
        }

        public void SetVisible(bool visible)
        {
            if (panelRoot != null)
            {
                panelRoot.SetActive(visible);
            }
        }

        public void OnResumeClicked()
        {
            GameManager.Instance?.SetPaused(false);
        }

        public void OnSaveClicked()
        {
            GameManager.Instance?.SaveCurrentGame();
        }

        public void OnLoadClicked()
        {
            GameManager.Instance?.LoadSavedGame();
            GameManager.Instance?.SetPaused(false);
        }

        public void OnMainMenuClicked()
        {
            GameManager.Instance?.ReturnToMainMenu();
        }
    }
}
