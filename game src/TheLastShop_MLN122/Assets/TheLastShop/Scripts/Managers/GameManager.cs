using TheLastShop.Data;
using TheLastShop.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

namespace TheLastShop.Managers
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private UIManager uiManager;
        [SerializeField] private MapManager mapManager;
        [SerializeField] private AudioClip roundTransitionClip;
        [SerializeField] private AudioClip gameplayMusicClip;

        private GameStats stats;
        private RoundData currentRound;
        private ChoiceData selectedChoice;
        private int selectedChoiceIndex = -1;
        private int currentRoundNumber = 1;
        private bool hasSelectedChoice;
        private bool isPaused;

        public void SetReferences(UIManager ui, MapManager map)
        {
            uiManager = ui;
            mapManager = map;
        }

        private void Start()
        {
            EnsureEventSystem();
            Time.timeScale = 1f;
            isPaused = false;
            BgmPlayer.Play(gameplayMusicClip, 9f, 0.18f);
            stats = GameStats.CreateInitialStats();
            LoadRound(1);
        }

        public void LoadRound(int roundIndex)
        {
            currentRoundNumber = roundIndex;
            hasSelectedChoice = false;
            selectedChoice = null;
            selectedChoiceIndex = -1;
            currentRound = RoundDatabase.GetRound(currentRoundNumber);

            if (currentRound == null)
            {
                Debug.LogError($"[GameManager] Round {currentRoundNumber} was not found in RoundDatabase.");
                return;
            }

            mapManager.ShowRoundBackground(currentRound.RoundNumber);
            uiManager.ShowRound(
                currentRound,
                stats,
                OnChoiceSelected,
                OnContinueClicked,
                PauseGame,
                ResumeGame,
                RestartGame,
                ReturnToMainMenu);
        }

        public void OnChoiceSelected(int choiceIndex)
        {
            if (isPaused)
            {
                return;
            }

            if (hasSelectedChoice)
            {
                return;
            }

            if (currentRound == null || choiceIndex < 0 || choiceIndex >= currentRound.Choices.Count)
            {
                Debug.LogWarning($"[GameManager] Invalid choice index {choiceIndex}.");
                return;
            }

            selectedChoice = currentRound.Choices[choiceIndex];
            selectedChoiceIndex = choiceIndex;
            ApplyChoiceEffects(selectedChoice);
            ShowResolvedState();
            ShowTheoryCard();
            hasSelectedChoice = true;
        }

        public void ApplyChoiceEffects(ChoiceData choice)
        {
            stats.Apply(choice);
        }

        public void ShowResolvedState()
        {
            uiManager.ShowChoiceResult(currentRound, selectedChoice, selectedChoiceIndex, stats);
        }

        public void ShowTheoryCard()
        {
            uiManager.ShowTheoryCard();
        }

        public void OnContinueClicked()
        {
            if (isPaused)
            {
                return;
            }

            SfxPlayer.Play(roundTransitionClip);

            if (currentRoundNumber >= RoundDatabase.TotalRounds)
            {
                LoadEndingScene();
                return;
            }

            GoToNextRound();
        }

        public void GoToNextRound()
        {
            LoadRound(currentRoundNumber + 1);
        }

        public void PauseGame()
        {
            if (isPaused)
            {
                return;
            }

            isPaused = true;
            Time.timeScale = 0f;
            BgmPlayer.Pause();
            uiManager.SetPausePanelVisible(true);
        }

        public void ResumeGame()
        {
            isPaused = false;
            Time.timeScale = 1f;
            BgmPlayer.Resume();
            uiManager.SetPausePanelVisible(false);
        }

        public void RestartGame()
        {
            isPaused = false;
            Time.timeScale = 1f;
            stats = GameStats.CreateInitialStats();
            uiManager.SetPausePanelVisible(false);
            LoadRound(1);
        }

        public void ReturnToMainMenu()
        {
            isPaused = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenuScene");
        }

        private void LoadEndingScene()
        {
            EndingType endingType = CalculateEndingType();
            GameResultData.SetResult(stats, endingType);
            SceneManager.LoadScene("EndingScene");
        }

        private EndingType CalculateEndingType()
        {
            if (stats.MonopolyPower >= 80 || stats.Competition <= 25)
            {
                return EndingType.Monopoly;
            }

            if (stats.Independence <= 40)
            {
                return EndingType.Dependent;
            }

            if (stats.Competition >= 50 && stats.Independence >= 50 && stats.MonopolyPower <= 60)
            {
                return EndingType.FairMarket;
            }

            if (stats.MonopolyPower > 60 || stats.Competition < 50)
            {
                return EndingType.Monopoly;
            }

            return EndingType.Dependent;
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
        private const string RoundTransitionClipPath = "Assets/TheLastShop/sound/lat_vo.mp3";
        private const string GameplayMusicClipPath = "Assets/TheLastShop/sound/voice/Đảng Đã Cho Ta Một Mùa Xuân.mp3";

        private void OnValidate()
        {
            if (roundTransitionClip == null)
            {
                roundTransitionClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(RoundTransitionClipPath);
            }

            gameplayMusicClip = LoadClip(gameplayMusicClip, GameplayMusicClipPath);
        }

        private static AudioClip LoadClip(AudioClip currentClip, string assetPath)
        {
            if (currentClip != null)
            {
                return currentClip;
            }

            return UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
        }
#endif
    }
}
