using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TheLastShop.Audio;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace TheLastShop.UI
{
    /// <summary>
    /// Handles the Main Menu button actions and instruction popup visibility.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string gameSceneName = "GameScene";
        [SerializeField] private GameObject instructionPopup;
        [SerializeField] private float actionDelay = 0.15f;
        [SerializeField] private AudioClip uiClickClip;
        [SerializeField] private AudioClip menuMusicClip;

        private void Start()
        {
            EnsureEventSystem();
            BgmPlayer.Play(menuMusicClip, 9f, 0.16f);
        }

        public void SetInstructionPopup(GameObject popup)
        {
            instructionPopup = popup;
        }

        public void PlayGameWithDelay()
        {
            SfxPlayer.Play(uiClickClip);
            StartCoroutine(PlayGameAfterDelay());
        }

        public void PlayGame()
        {
            if (!Application.CanStreamedLevelBeLoaded(gameSceneName))
            {
                Debug.LogError(
                    $"[MainMenuController] Could not load scene '{gameSceneName}'. " +
                    "Make sure the scene exists and is added to Build Settings.");
                return;
            }

            SceneManager.LoadScene(gameSceneName);
        }

        public void ShowInstructionsWithDelay()
        {
            SfxPlayer.Play(uiClickClip);
            StartCoroutine(ShowInstructionsAfterDelay());
        }

        public void ShowInstructions()
        {
            if (instructionPopup == null)
            {
                Debug.LogWarning("[MainMenuController] Instruction popup is not assigned.");
                return;
            }

            instructionPopup.SetActive(true);
        }

        public void HideInstructions()
        {
            if (instructionPopup == null)
            {
                Debug.LogWarning("[MainMenuController] Instruction popup is not assigned.");
                return;
            }

            SfxPlayer.Play(uiClickClip);
            instructionPopup.SetActive(false);
        }

        public void QuitGameWithDelay()
        {
            SfxPlayer.Play(uiClickClip);
            StartCoroutine(QuitGameAfterDelay());
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            Debug.Log("Quit Game clicked");
#endif
            Application.Quit();
        }

        private IEnumerator PlayGameAfterDelay()
        {
            yield return new WaitForSeconds(actionDelay);
            PlayGame();
        }

        private IEnumerator ShowInstructionsAfterDelay()
        {
            yield return new WaitForSeconds(actionDelay);
            ShowInstructions();
        }

        private IEnumerator QuitGameAfterDelay()
        {
            yield return new WaitForSeconds(actionDelay);
            QuitGame();
        }

        private static void EnsureEventSystem()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                GameObject eventSystemObject = new GameObject("EventSystem");
                eventSystemObject.AddComponent<EventSystem>();
                eventSystemObject.AddComponent<InputSystemUIInputModule>();
                return;
            }

            if (eventSystem.GetComponent<BaseInputModule>() == null)
            {
                eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
            }
        }

#if UNITY_EDITOR
        private const string UiClickClipPath = "Assets/TheLastShop/sound/ui_click.mp3";
        private const string MenuMusicClipPath = "Assets/TheLastShop/sound/voice/Đảng Đã Cho Ta Một Mùa Xuân.mp3";

        private void OnValidate()
        {
            if (uiClickClip == null)
            {
                uiClickClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(UiClickClipPath);
            }

            if (menuMusicClip == null)
            {
                menuMusicClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(MenuMusicClipPath);
            }
        }
#endif
    }
}
