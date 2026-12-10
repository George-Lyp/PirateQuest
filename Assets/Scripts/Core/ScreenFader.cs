using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PirateQuest.Core
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class ScreenFader : MonoBehaviour
    {
        public static ScreenFader Instance { get; private set; }

        [SerializeField] private float fadeDuration = 0.5f;

        private CanvasGroup canvasGroup;

        private void Awake()
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 1f;
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void Start()
        {
            if (canvasGroup.alpha >= 1f)
            {
                StartCoroutine(FadeIn());
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            StartCoroutine(FadeIn());
        }

        public IEnumerator FadeOut()
        {
            yield return Fade(1f, fadeDuration);
        }

        public IEnumerator FadeIn()
        {
            yield return Fade(0f, fadeDuration);
        }

        public void FadeOutThen(Action onComplete)
        {
            StartCoroutine(FadeOutThenRoutine(onComplete));
        }

        private IEnumerator FadeOutThenRoutine(Action onComplete)
        {
            yield return Fade(1f, fadeDuration);
            onComplete?.Invoke();
        }

        private IEnumerator Fade(float target, float duration)
        {
            canvasGroup.blocksRaycasts = true;

            float start = canvasGroup.alpha;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                canvasGroup.alpha = Mathf.Lerp(start, target, elapsed / duration);
                yield return null;
            }

            canvasGroup.alpha = target;
            canvasGroup.blocksRaycasts = target > 0.5f;
        }
    }
}
