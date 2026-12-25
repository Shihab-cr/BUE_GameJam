using DG.Tweening;
using UnityEngine;

public class UVLightText : MonoBehaviour
{
    private int DissolveAmoutID = Shader.PropertyToID("_DissolveAmount");

    private float DissloveTime = 0.75f;
    [SerializeField] private MeshRenderer normalTextMesh;
    [SerializeField] private MeshRenderer hiddenTextMesh;
    private MaterialPropertyBlock propertyBlock;
    private float hideDelay = 0;

    private void Awake() {
        propertyBlock = new MaterialPropertyBlock();
        HideHiddenText();
    }

    private void Update() {
        if (hideDelay <= 0) return;
        hideDelay -= Time.deltaTime;
        if (hideDelay <= 0) {
            HideHiddenText(false);
        }
    }
    public void ShowHiddenText() {
        if (hideDelay <= 0) {
            DOVirtual.Float(0, 1, DissloveTime, value => {
                SetDissolveAmount(normalTextMesh, value);
                SetDissolveAmount(hiddenTextMesh, 1 - value);
            }).SetEase(Ease.Linear);
        }
        hideDelay = 1;
    }
    private void HideHiddenText(bool instant = true) {
        if (instant) {
            SetDissolveAmount(normalTextMesh, 0);
            SetDissolveAmount(hiddenTextMesh, 1);
        } else {
            DOVirtual.Float(0, 1, DissloveTime, value => {
                SetDissolveAmount(normalTextMesh, 1 - value);
                SetDissolveAmount(hiddenTextMesh, value);
            }).SetEase(Ease.Linear);
        }
        
    }
    private void SetDissolveAmount(MeshRenderer meshRenderer, float amount) {
        meshRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(DissolveAmoutID, amount);
        meshRenderer.SetPropertyBlock(propertyBlock);
    }
}
