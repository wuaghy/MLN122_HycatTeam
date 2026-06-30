using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TheLastShop.UI
{
    /// <summary>
    /// Adds a subtle board-game style hover, press, and click bounce animation to a menu button.
    /// </summary>
    public class MenuButtonAnimator : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float hoverScale = 1.05f;
        [SerializeField] private float pressedScale = 0.92f;
        [SerializeField] private float clickShakeAmount = 6f;
        [SerializeField] private float clickShakeDuration = 0.18f;
        [SerializeField] private float animationSpeed = 12f;

        private RectTransform rectTransform;
        private Vector3 baseScale;
        private Quaternion baseRotation;
        private Vector2 baseAnchoredPosition;
        private Coroutine scaleCoroutine;
        private Coroutine clickCoroutine;
        private bool isPointerOver;
        private bool isPressed;

        private void Awake()
        {
            rectTransform = transform as RectTransform;
            baseScale = rectTransform != null ? rectTransform.localScale : Vector3.one;
            baseRotation = rectTransform != null ? rectTransform.localRotation : Quaternion.identity;
            baseAnchoredPosition = rectTransform != null ? rectTransform.anchoredPosition : Vector2.zero;
        }

        private void OnDisable()
        {
            if (scaleCoroutine != null)
            {
                StopCoroutine(scaleCoroutine);
                scaleCoroutine = null;
            }

            if (clickCoroutine != null)
            {
                StopCoroutine(clickCoroutine);
                clickCoroutine = null;
            }

            if (rectTransform != null)
            {
                rectTransform.localScale = baseScale;
                rectTransform.localRotation = baseRotation;
                rectTransform.anchoredPosition = baseAnchoredPosition;
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isPointerOver = true;

            if (!isPressed)
            {
                AnimateScale(baseScale * hoverScale);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isPointerOver = false;

            if (!isPressed)
            {
                AnimateScale(baseScale);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isPressed = true;
            AnimateScale(baseScale * pressedScale);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isPressed = false;
            AnimateScale(baseScale * (isPointerOver ? hoverScale : 1f));
            PlayClickFeedback();
        }

        public void PlayClickFeedback()
        {
            if (rectTransform == null)
            {
                return;
            }

            if (clickCoroutine != null)
            {
                StopCoroutine(clickCoroutine);
            }

            clickCoroutine = StartCoroutine(ClickFeedbackRoutine());
        }

        private void AnimateScale(Vector3 targetScale)
        {
            if (rectTransform == null)
            {
                return;
            }

            if (scaleCoroutine != null)
            {
                StopCoroutine(scaleCoroutine);
            }

            scaleCoroutine = StartCoroutine(ScaleRoutine(targetScale));
        }

        private IEnumerator ScaleRoutine(Vector3 targetScale)
        {
            while ((rectTransform.localScale - targetScale).sqrMagnitude > 0.0001f)
            {
                rectTransform.localScale = Vector3.Lerp(
                    rectTransform.localScale,
                    targetScale,
                    Time.unscaledDeltaTime * animationSpeed);

                yield return null;
            }

            rectTransform.localScale = targetScale;
            scaleCoroutine = null;
        }

        private IEnumerator ClickFeedbackRoutine()
        {
            if (scaleCoroutine != null)
            {
                StopCoroutine(scaleCoroutine);
                scaleCoroutine = null;
            }

            float duration = Mathf.Max(0.01f, clickShakeDuration);
            float elapsed = 0f;
            Vector3 hoverTargetScale = baseScale * (isPointerOver ? hoverScale : 1f);

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float normalizedTime = Mathf.Clamp01(elapsed / duration);

                float squash = Mathf.Sin(normalizedTime * Mathf.PI);
                float wobble = Mathf.Sin(normalizedTime * Mathf.PI * 4f) * (1f - normalizedTime);

                float scaleMultiplier = 1f - 0.06f * squash + 0.08f * normalizedTime;
                float rotationZ = wobble * 3f;
                float offsetX = wobble * clickShakeAmount;

                rectTransform.localScale = hoverTargetScale * scaleMultiplier;
                rectTransform.localRotation = baseRotation * Quaternion.Euler(0f, 0f, rotationZ);
                rectTransform.anchoredPosition = baseAnchoredPosition + new Vector2(offsetX, 0f);

                yield return null;
            }

            rectTransform.localRotation = baseRotation;
            rectTransform.anchoredPosition = baseAnchoredPosition;
            AnimateScale(hoverTargetScale);
            clickCoroutine = null;
        }
    }
}
