using TheLastShop.Data;
using TheLastShop.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TheLastShop.Managers
{
    public class EndingController : MonoBehaviour
    {
        [Header("Backgrounds")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Sprite monopolyBackground;
        [SerializeField] private Sprite dependentBackground;
        [SerializeField] private Sprite fairMarketBackground;

        [Header("Text")]
        [SerializeField] private TMP_Text endingTitleText;
        [SerializeField] private TMP_Text endingSubtitleText;
        [SerializeField] private TMP_Text lessonTitleText;
        [SerializeField] private TMP_Text lessonContentText;
        [SerializeField] private TMP_Text sourceText;
        [SerializeField] private TMP_Text finalStatsText;

        [Header("Buttons")]
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        [Header("Audio")]
        [SerializeField] private AudioClip uiClickClip;
        [SerializeField] private AudioClip endingMusicClip;

        public void SetReferences(
            Image background,
            Sprite monopoly,
            Sprite dependent,
            Sprite fairMarket,
            TMP_Text title,
            TMP_Text subtitle,
            TMP_Text lessonTitle,
            TMP_Text lessonContent,
            TMP_Text source,
            TMP_Text finalStats,
            Button restart,
            Button mainMenu)
        {
            backgroundImage = background;
            monopolyBackground = monopoly;
            dependentBackground = dependent;
            fairMarketBackground = fairMarket;
            endingTitleText = title;
            endingSubtitleText = subtitle;
            lessonTitleText = lessonTitle;
            lessonContentText = lessonContent;
            sourceText = source;
            finalStatsText = finalStats;
            restartButton = restart;
            mainMenuButton = mainMenu;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            BgmPlayer.Play(endingMusicClip, 9f, 0.18f);
            ShowEnding(GameResultData.EndingType);
            WireButtons();
        }

        private void ShowEnding(EndingType endingType)
        {
            EndingContent content = GetEndingContent(endingType);

            backgroundImage.sprite = content.Background;
            endingTitleText.text = "KẾT QUẢ CUỐI CÙNG";
            endingSubtitleText.text = content.Subtitle;
            lessonTitleText.text = content.LessonTitle;
            lessonContentText.text = content.LessonContent;
            sourceText.text = "Nguồn: Giáo trình Kinh tế chính trị Mác-Lênin; liên hệ Luật Cạnh tranh 2018.";
            finalStatsText.text = BuildFinalStatsText();
        }

        private EndingContent GetEndingContent(EndingType endingType)
        {
            switch (endingType)
            {
                case EndingType.Monopoly:
                    return new EndingContent(
                        monopolyBackground,
                        "Độc quyền áp đảo",
                        "Bài học: Cạnh tranh không được điều tiết có thể dẫn đến độc quyền",
                        "Khi quyền lực thị trường tập trung vào một chủ thể quá lớn, cạnh tranh bị suy giảm và người tiêu dùng có ít lựa chọn hơn. Ending này cho thấy quá trình từ cạnh tranh, phân hóa, tập trung tư bản đến độc quyền. Nếu không có cơ chế điều tiết phù hợp, doanh nghiệp nhỏ có thể bị loại bỏ và thị trường trở nên kém đa dạng.");

                case EndingType.Dependent:
                    return new EndingContent(
                        dependentBackground,
                        "Tồn tại nhưng phụ thuộc",
                        "Bài học: Độc quyền hiện đại có thể tạo ra sự phụ thuộc",
                        "Trong điều kiện hiện nay, độc quyền không nhất thiết phải làm mọi đối thủ biến mất. Một cửa hàng nhỏ có thể vẫn tồn tại, nhưng bị phụ thuộc vào nguồn cung, giá cả, hợp đồng hoặc kênh phân phối của doanh nghiệp lớn. Ending này cho thấy sự mất dần quyền tự chủ của chủ thể nhỏ trong thị trường bị chi phối.");

                default:
                    return new EndingContent(
                        fairMarketBackground,
                        "Thị trường cân bằng",
                        "Bài học: Cạnh tranh lành mạnh cần tự chủ và điều tiết",
                        "Thị trường phát triển lành mạnh khi có cạnh tranh, sự liên kết của các chủ thể nhỏ và vai trò điều tiết phù hợp của nhà nước. Điều tiết không nhằm xóa bỏ thị trường, mà nhằm bảo vệ cạnh tranh, hạn chế lạm dụng sức mạnh thị trường và bảo vệ lợi ích chung của xã hội.");
            }
        }

        private static string BuildFinalStatsText()
        {
            return
                "Chỉ số cuối cùng:\n" +
                $"Tiền: {GameResultData.Money}\n" +
                $"Khách hàng: {GameResultData.Customers}\n" +
                $"Tự chủ: {GameResultData.Independence}%\n" +
                $"Cạnh tranh: {GameResultData.Competition}%\n" +
                $"Sức mạnh độc quyền: {GameResultData.MonopolyPower}%";
        }

        private void WireButtons()
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(() =>
            {
                SfxPlayer.Play(uiClickClip);
                RestartGame();
            });

            mainMenuButton.onClick.RemoveAllListeners();
            mainMenuButton.onClick.AddListener(() =>
            {
                SfxPlayer.Play(uiClickClip);
                ReturnToMainMenu();
            });
        }

        private static void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("GameScene");
        }

        private static void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenuScene");
        }

        private readonly struct EndingContent
        {
            public readonly Sprite Background;
            public readonly string Subtitle;
            public readonly string LessonTitle;
            public readonly string LessonContent;

            public EndingContent(Sprite background, string subtitle, string lessonTitle, string lessonContent)
            {
                Background = background;
                Subtitle = subtitle;
                LessonTitle = lessonTitle;
                LessonContent = lessonContent;
            }
        }

#if UNITY_EDITOR
        private const string UiClickClipPath = "Assets/TheLastShop/sound/ui_click.mp3";
        private const string EndingMusicClipPath = "Assets/TheLastShop/sound/voice/Đảng Đã Cho Ta Một Mùa Xuân.mp3";

        private void OnValidate()
        {
            if (uiClickClip == null)
            {
                uiClickClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(UiClickClipPath);
            }

            if (endingMusicClip == null)
            {
                endingMusicClip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(EndingMusicClipPath);
            }
        }
#endif
    }
}
