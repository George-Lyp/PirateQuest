using UnityEngine;
using UnityEngine.UI;

namespace PirateQuest.UI
{
    public sealed class PixelNumber : MonoBehaviour
    {
        public const int MaxValue = 9999;

        [SerializeField] private Image[] digitImages = new Image[4];
        [SerializeField] private Sprite[] digitSprites = new Sprite[10];

        public void SetValue(int value)
        {
            value = Mathf.Clamp(value, 0, MaxValue);

            string digits = value.ToString();
            int count = digitImages.Length;

            for (int i = 0; i < count; i++)
            {
                int fromRight = count - 1 - i;
                bool used = fromRight < digits.Length;

                digitImages[i].enabled = used;

                if (used)
                {
                    char digitChar = digits[digits.Length - 1 - fromRight];
                    digitImages[i].sprite = digitSprites[digitChar == '0' ? 9 : digitChar - '1'];
                }
            }
        }
    }
}
