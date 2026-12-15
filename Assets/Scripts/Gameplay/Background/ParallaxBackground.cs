using UnityEngine;
using UnityEngine.UI;

namespace PirateQuest.Gameplay
{
    [RequireComponent(typeof(RawImage))]
    public sealed class ParallaxBackground : MonoBehaviour
    {
        [SerializeField] private float scrollSpeed = 0.55f;
        [SerializeField] private float pixelsPerUnit = 32f;
        [SerializeField] private float worldBottom = -3.1f;
        [SerializeField] private bool pixelSnap;
        [SerializeField] private UnityEngine.Camera targetCamera;

        private RawImage image;
        private float offset;

        private void Awake()
        {
            image = GetComponent<RawImage>();
            if (targetCamera == null) targetCamera = UnityEngine.Camera.main;
        }

        private void LateUpdate()
        {
            if (targetCamera == null || image == null || image.texture == null) return;

            offset += scrollSpeed * Time.deltaTime;

            float viewHeight = targetCamera.orthographicSize * 2f;
            float viewWidth = viewHeight * targetCamera.aspect;
            float worldWidth = image.texture.width / pixelsPerUnit;
            float worldHeight = image.texture.height / pixelsPerUnit;

            float uvWidth = viewWidth / worldWidth;
            float uvHeight = Mathf.Min(1f, viewHeight / worldHeight);
            float uvY = Mathf.Clamp((targetCamera.transform.position.y - viewHeight * 0.5f - worldBottom) / worldHeight, 0f, 1f - uvHeight);

            float uvX = offset / worldWidth + 0.5f * (1f - uvWidth);
            uvX = Mathf.Repeat(uvX, 1f);

            if (pixelSnap) uvX = Mathf.Round(uvX * image.texture.width) / image.texture.width;

            image.uvRect = new Rect(uvX, uvY, uvWidth, uvHeight);
        }
    }
}
