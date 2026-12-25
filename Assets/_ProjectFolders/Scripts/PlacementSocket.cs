

namespace EJETAGame
{
    using System;
    using Player.Interaction;
    using UnityEngine;
    using UnityEngine.Events;
    public class PlacementSocket : MonoBehaviour
    {

        [SerializeField] private ItemReceiver itemReceiver;
        [SerializeField] private Transform placementPoint;
        [SerializeField] private PlayerCarryController carryController;

        private bool hasObjectPlaced = false;
        private bool isLocked = false;
        private Collider objectCollider;

        public bool HasObjectPlaced => hasObjectPlaced;
        public bool IsLocked => isLocked;

        public UnityEvent OnObjectPlaced;

        void Awake()
        {
            objectCollider = GetComponent<Collider>();
            if (itemReceiver == null) itemReceiver = GetComponent<ItemReceiver>();

            if (placementPoint == null)
            {
                GameObject point = new GameObject("PlacementPoint");
                point.transform.SetParent(transform);
                Vector3 defaultPos = objectCollider != null
                    ? new Vector3(objectCollider.bounds.center.x, objectCollider.bounds.max.y, objectCollider.bounds.center.z)
                    : transform.position;

                point.transform.position = defaultPos;
                placementPoint = point.transform;
            }
        }

        void Start()
        {
            if (carryController == null)
            {
                carryController = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCarryController>();
            }
            if (itemReceiver == null)
            {
                itemReceiver = GetComponent<ItemReceiver>();
            }
        }

        public void PlaceItem()
        {
            if (!isLocked && !hasObjectPlaced && carryController.HasItem())
            {
                GameObject itemToPlace = carryController.GetCurrentItemObject();
                itemToPlace.transform.position = placementPoint.position;
                itemToPlace.transform.rotation = placementPoint.rotation;
                itemToPlace.transform.SetParent(placementPoint);

                carryController.RemoveItemFromHand();

                PickupItem itemPickupScript = itemToPlace.GetComponent<PickupItem>();
                if (itemPickupScript != null) itemPickupScript.enabled = true;

                foreach (Collider col in itemToPlace.GetComponentsInChildren<Collider>())
                {
                    col.enabled = true;
                }

                hasObjectPlaced = true;
                OnObjectPlaced?.Invoke();
            }
        }

        public void RetrieveItem()
        {
            if (isLocked || !hasObjectPlaced || carryController.HasItem()) return;

            PickupItem placedPickup = placementPoint.GetComponentInChildren<PickupItem>();
            if (placedPickup != null)
            {
                placedPickup.PickUp();
                hasObjectPlaced = false;
            }
        }

        void Update()
        {
            // Also handles the case where the player aimed directly at the item's collider to pick it up
            if (!isLocked && hasObjectPlaced && placementPoint.childCount == 0)
            {
                hasObjectPlaced = false;
            }
        }

        // Called by PuzzleManager only when ALL items in the puzzle are solved
         public void LockSocket()
        {
            isLocked = true;

            if (itemReceiver != null)
            {
                itemReceiver.enabled = false;
            }

            int defaultLayer = LayerMask.NameToLayer("Default");
            SetLayerRecursively(gameObject, defaultLayer);

            PickupItem placedPickup = placementPoint.GetComponentInChildren<PickupItem>();
            if (placedPickup != null)
            {
                placedPickup.enabled = false;
                SetLayerRecursively(placedPickup.gameObject, defaultLayer);
            }
        }

        private void SetLayerRecursively(GameObject obj, int newLayer)
        {
            obj.layer = newLayer;
            foreach (Transform child in obj.transform)
            {
                SetLayerRecursively(child.gameObject, newLayer);
            }
        }
    }
}


