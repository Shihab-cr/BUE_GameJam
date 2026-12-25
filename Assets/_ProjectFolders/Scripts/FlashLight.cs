using UnityEngine;

public class FlashLight : MonoBehaviour
{
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private GameObject flashlightLight;
    private float raycastDistance = 10;
    private RaycastHit[] hits = new RaycastHit[1];
    private bool isOn = false;

    private void Awake() {
        if (flashlightLight == null) {
            Debug.LogError("Flashlight light GameObject is not assigned.");
        }
        flashlightLight.SetActive(isOn);
    }

    private void Update() {

        if (Input.GetMouseButtonDown(0)) {
            ActivateFlashlight();
        }

        if (!isOn) return;
        int hitCount = Physics.RaycastNonAlloc(transform.position, transform.forward,
            hits, raycastDistance, interactableLayer, QueryTriggerInteraction.Collide);
        
        if (hitCount > 0 && hits[0].collider != null) {
            print($"Hit: {hits[0].collider.name}");
            if (hits[0].collider.TryGetComponent(out UVLightText uvLight)) {
                print("UVLightText component found!");
                uvLight.ShowHiddenText();
            }
        }
    }
    private void ActivateFlashlight() {
        isOn = !isOn;
        flashlightLight.SetActive(isOn);
    }

    private void OnDrawGizmos() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, transform.forward * raycastDistance);
    }
}
