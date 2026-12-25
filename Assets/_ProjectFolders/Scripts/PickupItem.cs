

namespace EJETAGame
{
    using Player.Interaction;
    using UnityEngine;
    using UnityEngine.Events;

    public class PickupItem : MonoBehaviour, IInteractable
    {
        public KeyCode interactionKey = KeyCode.E;
        [SerializeField] private ItemEnum currentItem;
        [SerializeField] private string pickupText = "Pickup";
        [SerializeField] private PlayerCarryController carryController;
        [SerializeField] private Quaternion itemPickupRotation = Quaternion.Euler(0, 0, 0);

        [Header("Physics References")]
        [SerializeField] private Rigidbody itemRb;
        [SerializeField] private Collider itemCollider;
        public UnityEvent OnPickUp;

        private void Start()
        {
            if (itemRb == null)
            {
                itemRb = GetComponent<Rigidbody>();
                if (itemRb == null) itemRb = GetComponentInChildren<Rigidbody>();
                if (itemRb == null) Debug.LogError(gameObject.name + " doesn't have a rigidbody component");
            }

            if (itemCollider == null)
            {
                itemCollider = GetComponent<Collider>();
                if (itemCollider == null) itemCollider = GetComponentInChildren<Collider>();
                if (itemCollider == null) Debug.LogError(gameObject.name + " doesn't have a collider component");
            }

            if (carryController == null)
            {
                carryController = FindFirstObjectByType<PlayerCarryController>();
                if (carryController == null)
                {
                    Debug.LogError(gameObject.name + " couldn't find PlayerCarryController in the scene!");
                }
            }
        }

        public void Interact()
        {
            if (Input.GetKeyDown(interactionKey))
            {
                PickUp();
                OnPickUp?.Invoke();
            }
        }

        public void PickUp()
        {
            if (carryController == null)
            {
                Debug.LogError($"[PickupItem] {name} failed: carryController is null.");
                return;
            }
            if (carryController.ItemHoldParent == null)
            {
                Debug.LogError($"[PickupItem] {name} failed: ItemHoldParent is not assigned on PlayerCarryController.");
                return;
            }
            if (carryController.HasItem())
            {
                Debug.LogWarning($"[PickupItem] {name} blocked: Player is already holding {carryController.GetCurrentItemObject().name}.");
                return;
            }

            if (itemRb != null) itemRb.isKinematic = true;
            if (itemCollider != null) itemCollider.enabled = false;

            transform.SetParent(carryController.ItemHoldParent);
            transform.localPosition = Vector3.zero;
            transform.localRotation = itemPickupRotation;

            carryController.SetCurrentItem(currentItem, gameObject);
            this.enabled = false;
        }

        public void OnPlacedOnSocket()
        {
            this.enabled = true;
            if (itemRb != null) itemRb.isKinematic = true;
            if (itemCollider != null) itemCollider.enabled = true;
        }

        public void OnDropped()
        {
            this.enabled = true;
            transform.SetParent(null);
            if (itemCollider != null) itemCollider.enabled = true;
            if (itemRb != null) itemRb.isKinematic = false;
        }

        public void OnInteractEnter()
        {
            if (carryController != null && !carryController.HasItem())
            {
                InteractionText.instance.SetText(pickupText + " " + interactionKey.ToString());
            }
        }

        public void OnInteractExit()
        {
        }
    }
}


