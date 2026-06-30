using UnityEngine;
using UnityEngine.UI;

namespace TheLastShop.Managers
{
    public class MapManager : MonoBehaviour
    {
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Sprite[] roundBackgrounds = new Sprite[7];

        public void SetReferences(Image image, Sprite[] sprites)
        {
            backgroundImage = image;
            roundBackgrounds = sprites;
        }

        public void ShowRoundBackground(int roundNumber)
        {
            if (backgroundImage == null)
            {
                Debug.LogWarning("[MapManager] Background image is not assigned.");
                return;
            }

            int spriteIndex = roundNumber - 1;
            if (roundBackgrounds == null || spriteIndex < 0 || spriteIndex >= roundBackgrounds.Length)
            {
                Debug.LogWarning($"[MapManager] No background slot configured for round {roundNumber}.");
                return;
            }

            if (roundBackgrounds[spriteIndex] == null)
            {
                Debug.LogWarning($"[MapManager] Background sprite for round {roundNumber} is missing.");
                return;
            }

            backgroundImage.sprite = roundBackgrounds[spriteIndex];
        }
    }
}
