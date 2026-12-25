

namespace EJETAGame
{
    using Player.Interaction;
    using UnityEngine;
    using System;
    using UnityEngine.Events;

    public class ItemReceiver : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemEnum requiredTool = ItemEnum.None;
        [SerializeField] private PlayerCarryController carryController;
        [SerializeField] private string placePrompt = "Place";
        [SerializeField] private string takePrompt = "Take";
        public KeyCode interactionKey = KeyCode.E;
        public UnityEvent OnToolUsed;

        private PlacementSocket placementSocket;

        private void Awake()
        {
            placementSocket = GetComponent<PlacementSocket>();
        }

        void Start()
        {
            if (carryController == null)
            {
                carryController = FindFirstObjectByType<PlayerCarryController>();
            }
        }

        public void Interact()
        {
            if (!Input.GetKeyDown(interactionKey)) return;

            if (placementSocket != null)
            {
                if (placementSocket.IsLocked) return;

                if (!placementSocket.HasObjectPlaced && CanAcceptHeldItem())
                {
                    placementSocket.PlaceItem();
                    UpdatePrompt();
                }
                else if (placementSocket.HasObjectPlaced && !carryController.HasItem())
                {
                    placementSocket.RetrieveItem();
                    UpdatePrompt();
                }
                return;
            }

            if (CanAcceptHeldItem())
            {
                OnToolUsed?.Invoke();
                UpdatePrompt();
            }
        }

        private bool CanAcceptHeldItem()
        {
            if (carryController == null || !carryController.HasItem()) return false;
            return requiredTool == ItemEnum.None || carryController.GetCurrentItem() == requiredTool;
        }

        public void OnInteractEnter()
        {
            UpdatePrompt();
        }

        public void OnInteractExit()
        {
            InteractionText.instance.SetText(string.Empty);
        }

        private void UpdatePrompt()
        {
            if (placementSocket != null)
            {
                if (placementSocket.IsLocked)
                {
                    InteractionText.instance.SetText(string.Empty);
                    return;
                }

                if (!placementSocket.HasObjectPlaced && CanAcceptHeldItem())
                {
                    InteractionText.instance.SetText(placePrompt + " " + interactionKey.ToString());
                }
                else if (placementSocket.HasObjectPlaced && !carryController.HasItem())
                {
                    InteractionText.instance.SetText(takePrompt + " " + interactionKey.ToString());
                }
                else
                {
                    InteractionText.instance.SetText(string.Empty);
                }
                return;
            }

            if (CanAcceptHeldItem())
            {
                InteractionText.instance.SetText(placePrompt + " " + interactionKey.ToString());
            }
            else
            {
                InteractionText.instance.SetText(string.Empty);
            }
        }
    }
}


