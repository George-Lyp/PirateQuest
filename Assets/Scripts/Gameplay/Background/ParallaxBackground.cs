using UnityEngine;
using UnityEngine.UI;

namespace PirateQuest.Gameplay
{
    [RequireComponent(typeof(RawImage))]
    public sealed class ParallaxBackground : MonoBehaviour
    {
        [SerializeField] private float pixelsPerSecond = 6f;

        private RawImage image;
        private float offset;

        private void Awake()
        {
            image = GetComponent<RawImage>();

            if (image != null && image.texture != null)
            {
                image.texture.wrapMode = TextureWrapMode.Repeat;
            }
        }

        private void LateUpdate()
        {
            if (image == null || image.texture == null)
            {
                return;
            }

            float width = image.texture.width;
            offset += pixelsPerSecond * Time.deltaTime / width;
            offset = Mathf.Repeat(offset, 1f);

            image.uvRect = new Rect(offset, 0f, 1f, 1f);
        }
    }
}
