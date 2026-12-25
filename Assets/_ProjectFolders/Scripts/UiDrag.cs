using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class UiDrag : MonoBehaviour, IDragHandler, IEndDragHandler
{
    private static int completedShaped = 0;
    private const int totalShape = 6;

    [SerializeField] private Transform target;
    [SerializeField] private string CallNumber;
    [SerializeField] private string CallSubText;
    [SerializeField] private string timeText;
    [SerializeField] private TextMeshProUGUI numberText;
    [SerializeField] private TextMeshProUGUI subText;
    [SerializeField] private TextMeshProUGUI timeTextUI;
    [SerializeField] private UnityEvent OnComplete;
    private Vector3 originalPosition;
    private bool canDrag = true;

    private void Awake() {
        if (numberText == null || subText == null || timeTextUI == null) {
            Debug.LogError("TextMeshProUGUI references are not assigned in the inspector.");
            return;
        }
        numberText.text = CallNumber;
        subText.text = CallSubText;
        timeTextUI.text = timeText;
    }

    private void OnEnable() {
        originalPosition = transform.position;
    }

    public void OnDrag(PointerEventData eventData) {
        if (!canDrag) return;
        transform.position = Input.mousePosition;
        transform.SetAsLastSibling();
    }

    public void OnEndDrag(PointerEventData eventData) {
        if (!canDrag) return;
        if (InRage()) {
            canDrag = false;
            FixIt();
            completedShaped++;
            if (completedShaped == totalShape) {
                Invoke(nameof(Completing), 1);
            }
        } else {
            transform.position = originalPosition;
        }
    }
    private void FixIt() {
        transform.position = target.position + new Vector3(37, 0, 0);
        RectTransform rectTransform = GetComponent<RectTransform>();
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 850);
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 70);
    }
    private void Completing() {
        OnComplete?.Invoke();
    }
    private bool InRage() {
        return Mathf.Abs(transform.position.y - target.position.y) <= 70 &&
            Mathf.Abs(transform.position.x - target.position.x) <= 350;
    }

    private void OnDestroy() {
        completedShaped = 0;
    }
}
