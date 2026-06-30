using System;
using System.Collections.Generic;
using TheLastShop.Audio;
using TheLastShop.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TheLastShop.Managers
{
    public class UIManager : MonoBehaviour
    {
        [Header("HUD")]
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text customersText;
        [SerializeField] private TMP_Text independenceText;
        [SerializeField] private TMP_Text competitionText;
        [SerializeField] private TMP_Text monopolyPowerText;
        [SerializeField] private Button pauseButton;

        [Header("Round Panel")]
        [SerializeField] private GameObject selectingGroup;
        [SerializeField] private GameObject resolvedGroup;
        [SerializeField] private GameObject resolvedChoiceFrame;
        [SerializeField] private TMP_Text roundTitleText;
        [SerializeField] private TMP_Text roundDescriptionText;
        [SerializeField] private List<Button> choiceButtons = new List<Button>();
        [SerializeField] private List<TMP_Text> choiceButtonTexts = new List<TMP_Text>();
        [SerializeField] private TMP_Text selectedChoiceTitleText;
        [SerializeField] private TMP_Text selectedChoiceText;
        [SerializeField] private TMP_Text choiceFeedbackText;
        [SerializeField] private TMP_Text resultRowText;
        [SerializeField] private Button continueButton;

        [Header("Theory Card")]
        [SerializeField] private GameObject theoryCardPanel;
        [SerializeField] private TMP_Text theoryTitleText;
        [SerializeField] private TMP_Text theoryContentText;
        [SerializeField] private TMP_Text theorySourceText;

        [Header("Pause")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button menuButton;

        [Header("Audio")]
        [SerializeField] private AudioClip choiceSelectClip;
        [SerializeField] private AudioClip theoryPopupClip;
        [SerializeField] private AudioClip uiClickClip;

        private Action<int> choiceSelected;
        private readonly List<Vector2> choiceButtonDefaultPositions = new List<Vector2>();
        private readonly List<Vector2> choiceButtonDefaultSizes = new List<Vector2>();
        private const float ChoiceButtonHorizontalPadding = 72f;
        private const float ChoiceButtonGap = 12f;
        private const float ChoiceFontMinSize = 14f;
        private const float ChoiceFontMaxSize = 25f;
        public void SetReferences(
            TMP_Text money,
            TMP_Text customers,
            TMP_Text independence,
            TMP_Text competition,
            TMP_Text monopolyPower,
            Button pause,
            GameObject selecting,
            GameObject resolved,
            GameObject resolvedFrame,
            TMP_Text roundTitle,
            TMP_Text roundDescription,
            List<Button> choices,
            List<TMP_Text> choiceTexts,
            TMP_Text selectedChoiceTitle,
            TMP_Text selectedChoice,
            TMP_Text feedback,
            TMP_Text resultRow,
            Button continueBtn,
            GameObject theoryPanel,
            TMP_Text theoryTitle,
            TMP_Text theoryContent,
            TMP_Text theorySource,
            GameObject pausePanelObject,
            Button resume,
            Button restart,
            Button menu)
        {
            moneyText = money;
            customersText = customers;
            independenceText = independence;
            competitionText = competition;
            monopolyPowerText = monopolyPower;
            pauseButton = pause;
            selectingGroup = selecting;
            resolvedGroup = resolved;
            resolvedChoiceFrame = resolvedFrame;
            roundTitleText = roundTitle;
            roundDescriptionText = roundDescription;
            choiceButtons = choices;
            choiceButtonTexts = choiceTexts;
            selectedChoiceTitleText = selectedChoiceTitle;
            selectedChoiceText = selectedChoice;
            choiceFeedbackText = feedback;
            resultRowText = resultRow;
            continueButton = continueBtn;
            theoryCardPanel = theoryPanel;
            theoryTitleText = theoryTitle;
            theoryContentText = theoryContent;
            theorySourceText = theorySource;
            pausePanel = pausePanelObject;
            resumeButton = resume;
            restartButton = restart;
            menuButton = menu;
        }

        public void ShowRound(
            RoundData round,
            GameStats stats,
            Action<int> onChoiceSelected,
            Action onContinueClicked,
            Action onPauseClicked,
            Action onResumeClicked,
            Action onRestartClicked,
            Action onMenuClicked)
        {
            choiceSelected = onChoiceSelected;

            UpdateHud(stats);

            roundTitleText.text = round.Title;
            roundDescriptionText.text = round.Description;

            selectingGroup.SetActive(true);
            resolvedGroup.SetActive(false);
            theoryCardPanel.SetActive(false);
            pausePanel.SetActive(false);
            SetGroupRaycastTarget(selectingGroup, true);
            SetGroupRaycastTarget(resolvedGroup, false);
            SetGroupRaycastTarget(theoryCardPanel, false);
            SetGroupRaycastTarget(pausePanel, false);
            roundTitleText.gameObject.SetActive(true);
            roundDescriptionText.gameObject.SetActive(true);
            SetSelectedChoiceHeaderVisible(false);
            SetResolvedChoiceAnchorVisible(false);
            resolvedGroup.transform.SetAsLastSibling();

            CacheChoiceButtonLayout();
            WireChoiceButtons(round.Choices);
            WireButton(continueButton, onContinueClicked);
            WireButton(pauseButton, onPauseClicked, uiClickClip);
            WireButton(resumeButton, onResumeClicked, uiClickClip);
            WireButton(restartButton, onRestartClicked, uiClickClip);
            WireButton(menuButton, onMenuClicked, uiClickClip);
        }

        public void ShowChoiceResult(RoundData round, ChoiceData choice, int selectedChoiceIndex, GameStats stats)
        {
            UpdateHud(stats);

            selectingGroup.SetActive(false);
            resolvedGroup.SetActive(true);
            SetGroupRaycastTarget(selectingGroup, false);
            SetGroupRaycastTarget(resolvedGroup, true);
            roundTitleText.gameObject.SetActive(false);
            roundDescriptionText.gameObject.SetActive(false);
            SetSelectedChoiceHeaderVisible(true);
            SetResolvedChoiceAnchorVisible(true);
            selectedChoiceText.text = choice.Text;
            choiceFeedbackText.text = choice.Feedback;
            HideAllChoiceButtons();
            resultRowText.text = BuildResultRow(choice);

            theoryTitleText.text = round.TheoryTitle;
            theoryContentText.text = round.TheoryContent;
            theorySourceText.text = round.TheorySource;
        }

        public void ShowTheoryCard()
        {
            theoryCardPanel.SetActive(true);
            SetGroupRaycastTarget(theoryCardPanel, true);
            SfxPlayer.Play(theoryPopupClip);
        }

        public void UpdateHud(GameStats stats)
        {
            moneyText.text = stats.GetFormattedMoney();
            customersText.text = $"{stats.Customers} / 200";
            independenceText.text = $"{stats.Independence}%";
            competitionText.text = $"{stats.Competition}%";
            monopolyPowerText.text = $"{stats.MonopolyPower}%";
        }

        public void SetPausePanelVisible(bool isVisible)
        {
            pausePanel.SetActive(isVisible);
            SetGroupRaycastTarget(pausePanel, isVisible);
        }

        private void WireChoiceButtons(IReadOnlyList<ChoiceData> choices)
        {
            for (int i = 0; i < choiceButtons.Count; i++)
            {
                Button button = choiceButtons[i];
                TMP_Text label = choiceButtonTexts[i];

                button.onClick.RemoveAllListeners();

                if (i >= choices.Count)
                {
                    button.gameObject.SetActive(false);
                    continue;
                }

                int choiceIndex = i;
                ChoiceData choice = choices[i];
                button.transform.SetParent(selectingGroup.transform, false);
                button.gameObject.SetActive(true);
                button.interactable = true;
                SetButtonRaycastTarget(button, true);
                if (button.image != null)
                {
                    button.image.color = Color.white;
                }
                label.text = choice.Text;
                label.fontStyle = FontStyles.Bold;
                LayoutChoiceButton(i, choice.Text, true);
                button.onClick.AddListener(() =>
                {
                    SfxPlayer.Play(choiceSelectClip);
                    choiceSelected?.Invoke(choiceIndex);
                });
            }
        }

        private void CacheChoiceButtonLayout()
        {
            if (choiceButtonDefaultPositions.Count == choiceButtons.Count)
            {
                return;
            }

            choiceButtonDefaultPositions.Clear();
            choiceButtonDefaultSizes.Clear();
            foreach (Button button in choiceButtons)
            {
                RectTransform rectTransform = button.GetComponent<RectTransform>();
                choiceButtonDefaultPositions.Add(rectTransform.anchoredPosition);
                choiceButtonDefaultSizes.Add(rectTransform.sizeDelta);
            }
        }

        private void HideAllChoiceButtons()
        {
            for (int i = 0; i < choiceButtons.Count; i++)
            {
                choiceButtons[i].gameObject.SetActive(false);
            }
        }

        private void LayoutChoiceButton(int buttonIndex, string text, bool useStackedPosition)
        {
            if (buttonIndex < 0 || buttonIndex >= choiceButtons.Count || buttonIndex >= choiceButtonTexts.Count)
            {
                return;
            }

            RectTransform buttonRect = choiceButtons[buttonIndex].GetComponent<RectTransform>();
            TMP_Text label = choiceButtonTexts[buttonIndex];
            RectTransform labelRect = label.rectTransform;
            Vector2 defaultSize = choiceButtonDefaultSizes.Count > buttonIndex
                ? choiceButtonDefaultSizes[buttonIndex]
                : buttonRect.sizeDelta;

            label.text = text;
            label.enableAutoSizing = true;
            label.fontSizeMin = ChoiceFontMinSize;
            label.fontSizeMax = ChoiceFontMaxSize;
            label.enableWordWrapping = true;
            label.overflowMode = TextOverflowModes.Truncate;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.raycastTarget = false;

            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(ChoiceButtonHorizontalPadding * 0.5f, 8f);
            labelRect.offsetMax = new Vector2(-ChoiceButtonHorizontalPadding * 0.5f, -8f);

            buttonRect.sizeDelta = defaultSize;

            if (useStackedPosition && choiceButtonDefaultPositions.Count > 0)
            {
                float topY = choiceButtonDefaultPositions[0].y;
                float y = topY;

                for (int i = 0; i < buttonIndex; i++)
                {
                    Vector2 previousSize = choiceButtonDefaultSizes.Count > i
                        ? choiceButtonDefaultSizes[i]
                        : choiceButtons[i].GetComponent<RectTransform>().sizeDelta;
                    y -= (previousSize.y * 0.5f) + ChoiceButtonGap + (defaultSize.y * 0.5f);
                }

                buttonRect.anchoredPosition = new Vector2(choiceButtonDefaultPositions[0].x, y);
            }
        }

        private static void WireButton(Button button, Action action, AudioClip clickClip = null)
        {
            if (button == null)
            {
                return;
            }

            button.onClick.RemoveAllListeners();
            SetButtonRaycastTarget(button, true);
            button.onClick.AddListener(() =>
            {
                SfxPlayer.Play(clickClip);
                action?.Invoke();
            });
        }

#if UNITY_EDITOR
        private const string ChoiceSelectClipPath = "Assets/TheLastShop/sound/click_multiplequestion.mp3";
        private const string TheoryPopupClipPath = "Assets/TheLastShop/sound/notification_popup.mp3";
        private const string UiClickClipPath = "Assets/TheLastShop/sound/ui_click.mp3";

        private void OnValidate()
        {
            choiceSelectClip = LoadClip(choiceSelectClip, ChoiceSelectClipPath);
            theoryPopupClip = LoadClip(theoryPopupClip, TheoryPopupClipPath);
            uiClickClip = LoadClip(uiClickClip, UiClickClipPath);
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

        private void SetSelectedChoiceHeaderVisible(bool isVisible)
        {            
            if (selectedChoiceTitleText != null)
            {
                selectedChoiceTitleText.gameObject.SetActive(isVisible);
            }

            if (selectedChoiceText != null)
            {
                selectedChoiceText.gameObject.SetActive(isVisible);
            }
        }

        private void SetResolvedChoiceAnchorVisible(bool isVisible)
        {
            if (resolvedChoiceFrame != null)
            {
                resolvedChoiceFrame.SetActive(isVisible);
            }
        }

        private static void SetGroupRaycastTarget(GameObject group, bool isEnabled)
        {
            if (group == null)
            {
                return;
            }

            Graphic[] graphics = group.GetComponentsInChildren<Graphic>(true);
            foreach (Graphic graphic in graphics)
            {
                graphic.raycastTarget = false;
            }

            if (!isEnabled)
            {
                return;
            }

            Button[] buttons = group.GetComponentsInChildren<Button>(true);
            foreach (Button button in buttons)
            {
                SetButtonRaycastTarget(button, true);
            }
        }

        private static void SetButtonRaycastTarget(Button button, bool isEnabled)
        {
            if (button == null || button.targetGraphic == null)
            {
                return;
            }

            button.targetGraphic.raycastTarget = isEnabled;
        }

        private static string BuildResultRow(ChoiceData choice)
        {
            return
                $"Tiền {FormatEffect(choice.MoneyEffect)} | " +
                $"Khách {FormatEffect(choice.CustomersEffect)}\n" +
                $"Tự chủ {FormatEffect(choice.IndependenceEffect)} | " +
                $"Cạnh tranh {FormatEffect(choice.CompetitionEffect)} | " +
                $"Độc quyền {FormatEffect(choice.MonopolyPowerEffect)}";
        }

        private static string FormatEffect(int value)
        {
            return value > 0 ? $"+{value}" : value.ToString();
        }
    }
}
