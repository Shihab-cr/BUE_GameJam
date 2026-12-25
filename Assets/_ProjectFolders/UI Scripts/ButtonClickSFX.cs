using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonClickSFX : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData) {
        SFXManager.Instance.PlayClickSound();
    }
}
