using EJETAGame;

using UnityEngine;

public class PlayerCarryController : MonoBehaviour
{
    [Header("Hand Reference")]
    [Tooltip("Assign the hand/hold Transform under your Player Camera here.")]
    [SerializeField] private Transform itemHoldParent;
    public Transform ItemHoldParent => itemHoldParent;

    private ItemEnum currItemEnum;
    public KeyCode dropItemKey = KeyCode.G;
    private GameObject currItemObject;

    private void Start()
    {
        if (itemHoldParent == null)
        {
            Debug.LogError(gameObject.name + " doesn't have an itemHoldParent assigned in PlayerCarryController!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(dropItemKey) && currItemObject != null)
        {
            DropItem();
        }
    }

    public void DropItem()
    {
        if (currItemObject != null)
        {
            currItemObject.transform.SetParent(null);

            PickupItem itemPickup = currItemObject.GetComponent<PickupItem>();
            if (itemPickup != null)
            {
                itemPickup.OnDropped();
            }
            else
            {
                Rigidbody itemRb = currItemObject.GetComponent<Rigidbody>();
                Collider itemCol = currItemObject.GetComponent<Collider>();
                if (itemCol != null) itemCol.enabled = true;
                if (itemRb != null) itemRb.isKinematic = false;
            }

            currItemObject = null;
            currItemEnum = ItemEnum.None;
        }
    }

    public void SetCurrentItem(ItemEnum itemEnum, GameObject itemObject)
    {
        currItemEnum = itemEnum;
        currItemObject = itemObject;
    }

    public bool HasItem()
    {
        return currItemObject != null;
    }

    public ItemEnum GetCurrentItem()
    {
        return currItemEnum;
    }

    public GameObject GetCurrentItemObject()
    {
        return currItemObject;
    }

    public void RemoveItemFromHand()
    {
        currItemEnum = ItemEnum.None;
        currItemObject = null;
    }
}
