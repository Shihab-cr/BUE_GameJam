using DG.Tweening;
using UnityEngine;

public class UIAnimation : MonoBehaviour
{
    private enum AnimationType
    {
        FadeIn,
        SlideIn,
        ScrollDown,
        ScaleDownAndRotate
    }
    [SerializeField] private AnimationType animationType;
    [SerializeField] private float animationTime = 1;
    [SerializeField] private float delay = 0;
    [Header("Slide In Settings")]
    [SerializeField] private Vector2 slideInStartPosition = new Vector2(-520, 0);

    private void OnEnable() {
        PlayAnimation();
    }
    private void PlayAnimation() {
        switch (animationType) {
            case AnimationType.FadeIn:
                FadeIn();
                break;
            case AnimationType.SlideIn:
                SlideIn();
                break;
            case AnimationType.ScrollDown:
                ScrollDown();
                break;
            case AnimationType.ScaleDownAndRotate:
                ScaleDownAndRotate();
                break;
        }
    }
    public void Redo() {
        PlayAnimation();
    }
    private void FadeIn() {
        CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1, animationTime).SetDelay(delay);
    }
    private void ScrollDown() {
        RectTransform rectTransform = GetComponent<RectTransform>();
        float height = rectTransform.rect.height;
        rectTransform.DOAnchorPosY(rectTransform.anchoredPosition.y + height, animationTime)
            .SetEase(Ease.Linear).SetDelay(delay);
    }
    private void SlideIn() {
        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.anchoredPosition = slideInStartPosition;
        rectTransform.DOAnchorPosX(0, animationTime).SetEase(Ease.OutBack).SetDelay(delay);
    }
    private void ScaleDownAndRotate() {
        transform.localScale = Vector3.one * 1.5f;
        transform.DOScale(Vector3.one, animationTime).SetEase(Ease.OutBack).SetDelay(delay);
        // give a random rotation beteen -3 and 3 degrees
        float randomRotation = Random.Range(-3f, 3f);
        transform.DORotate(new Vector3(0, 0, randomRotation), animationTime)
            .SetEase(Ease.OutBack).SetDelay(delay);
    }
}