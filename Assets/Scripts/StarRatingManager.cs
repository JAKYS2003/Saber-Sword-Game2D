using UnityEngine;
using UnityEngine.UI;

public class StarRatingManager : MonoBehaviour
{
    [Header("Star Settings")]
    [SerializeField] private Image[] starImages;
    [SerializeField] private Sprite starFull;
    [SerializeField] private Sprite starEmpty;

    [Header("Coin Thresholds")]
    [SerializeField] private int oneStarThreshold = 5;
    [SerializeField] private int twoStarThreshold = 10;
    [SerializeField] private int threeStarThreshold = 15;

    [ContextMenu("Force Update Sprites")]
    public void ForceUpdateSprites()
    {
        // Chỉ cập nhật sprite, không dùng currentCoin ở đây
        for (int i = 0; i < starImages.Length; i++)
        {
            starImages[i].sprite = starFull;
            starImages[i].color = Color.white;
        }
    }

    public void UpdateStarRating(int coinsCollected)
    {
        if (starImages == null || starImages.Length < 3) return;

        int starsEarned = CalculateStars(coinsCollected);

        for (int i = 0; i < starImages.Length; i++)
        {
            starImages[i].sprite = i < starsEarned ? starFull : starEmpty;
            starImages[i].color = Color.white;
        }
    }

    private int CalculateStars(int coins)
    {
        if (coins >= threeStarThreshold) return 3;
        if (coins >= twoStarThreshold) return 2;
        if (coins >= oneStarThreshold) return 1;
        return 0;
    }
}