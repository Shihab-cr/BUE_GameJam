using Player.Interaction;
using UnityEngine;
using UnityEngine.Events;

namespace EJETAGame
{
    public class UseItem : MonoBehaviour, IInteractable
    {
        [SerializeField] private KeyCode interactBinding = KeyCode.E;
        [SerializeField] private PlayerCarryController playerCarryController;
        [SerializeField] private ItemEnum requiredItem;

        [Header("Prompts")]
        [SerializeField] private string promptMessage = "Use tool";
        [Tooltip("Optional text shown if the player looks at this without holding the item. Leave empty to hide prompt.")]
        [SerializeField] private string missingItemPrompt = "";

        public UnityEvent OnItemUsed;

        private void Start()
        {
            if (playerCarryController == null)
            {
                playerCarryController = FindFirstObjectByType<PlayerCarryController>();
            }
        }

        public void Interact()
        {
            if (!Input.GetKeyDown(interactBinding)) return;

            if (HasRequiredItem())
            {
                OnItemUsed?.Invoke();
            }
        }

        private bool HasRequiredItem()
        {
            return playerCarryController != null
                && playerCarryController.HasItem()
                && requiredItem != ItemEnum.None
                && playerCarryController.GetCurrentItem() == requiredItem;
        }

        public void OnInteractEnter()
        {
            if (HasRequiredItem())
            {
                InteractionText.instance.SetText($"[{interactBinding}] {promptMessage}");
            }
            else if (!string.IsNullOrEmpty(missingItemPrompt))
            {
                InteractionText.instance.SetText(missingItemPrompt);
            }
            else
            {
                InteractionText.instance.SetText(string.Empty);
            }
        }

        public void OnInteractExit()
        {
            InteractionText.instance.SetText(string.Empty);
        }
    }
}
