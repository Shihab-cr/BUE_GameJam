using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HoverAnimation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler {

    private Image image;
    private RectTransform rectTransform;
    [SerializeField] private float offset = 520;
    [SerializeField] private Sprite hoverSprite;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private float animationDuration = 1f;


    private void Awake() {
        image = transform.GetChild(0).GetComponent<Image>();
        rectTransform = transform.GetChild(0).GetComponent<RectTransform>();
    }
    public void OnPointerEnter(PointerEventData eventData) {
        image.sprite = hoverSprite;
        SFXManager.Instance.PlayHoverSound();
        EntranceAnimation();
    }

    public void OnPointerExit(PointerEventData eventData) {
        image.sprite = defaultSprite;
        //EntranceAnimation();
    }
    public void OnPointerDown(PointerEventData eventData) {
        SFXManager.Instance.PlayClickSound();
    }
    private void EntranceAnimation() {
        // move the button from the left side of the screen to its original position
        //float startPosition = transform.position.x - offset;
        //transform.DOMoveX(transform.position.x, 1f).From(startPosition).SetEase(Ease.OutBack);
        rectTransform.DOKill();
        rectTransform.anchoredPosition = new Vector2(-offset, rectTransform.anchoredPosition.y);
        rectTransform.DOAnchorPosX(0, animationDuration).SetEase(Ease.OutBack);
    }
}