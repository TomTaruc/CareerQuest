using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CareerQuest.Core
{
    /// <summary>
    /// Handles smooth fade scene transitions with duplicate-transition protection
    /// and reduced-motion support.
    /// </summary>
    public class SceneTransitionService : MonoBehaviour
    {
        public bool IsTransitioning { get; private set; }

        private Canvas _fadeCanvas;
        private Image _fadeImage;

        private void Awake()
        {
            EnsureFadeOverlay();
        }

        private void EnsureFadeOverlay()
        {
            if (_fadeCanvas != null) return;

            var canvasGo = new GameObject("SceneTransitionCanvas");
            canvasGo.transform.SetParent(transform, false);
            _fadeCanvas = canvasGo.AddComponent<Canvas>();
            _fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _fadeCanvas.sortingOrder = 999;

            var imgGo = new GameObject("FadeBackdrop");
            imgGo.transform.SetParent(canvasGo.transform, false);
            _fadeImage = imgGo.AddComponent<Image>();
            _fadeImage.color = new Color(0.078f, 0.141f, 0.188f, 0f); // #142430 dark navy
            _fadeImage.raycastTarget = false;

            var rt = _fadeImage.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public void LoadScene(string sceneName, bool reducedMotion = false, Action onAfterLoad = null)
        {
            if (IsTransitioning) return;
            StartCoroutine(TransitionRoutine(sceneName, reducedMotion, onAfterLoad));
        }

        private IEnumerator TransitionRoutine(string sceneName, bool reducedMotion, Action onAfterLoad)
        {
            IsTransitioning = true;
            EnsureFadeOverlay();
            _fadeImage.raycastTarget = true;

            float duration = reducedMotion ? 0.04f : 0.22f;
            yield return Fade(0f, 1f, duration);

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            if (op != null)
            {
                while (!op.isDone)
                {
                    yield return null;
                }
            }

            onAfterLoad?.Invoke();

            yield return Fade(1f, 0f, duration);
            _fadeImage.raycastTarget = false;
            IsTransitioning = false;
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            float elapsed = 0f;
            Color c = _fadeImage.color;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                c.a = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
                _fadeImage.color = c;
                yield return null;
            }
            c.a = to;
            _fadeImage.color = c;
        }
    }
}
