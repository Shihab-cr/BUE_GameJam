namespace EJETAGame
{
    using UnityEngine;
    using UnityEngine.Events;
    public class HintInteractionLogic : MonoBehaviour, IInteractable
    {
        [SerializeField] private KeyCode interactionKey = KeyCode.E;
        [SerializeField] private string pickupText = "Read";
        public UnityEvent OnInteraction;
        private bool canInteract = true;
        public void Interact()
        {
            if(Input.GetKeyDown(interactionKey) && canInteract)
            {
                OnInteraction?.Invoke();
                canInteract = false;
            }
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public void OnInteractEnter()
        {
            InteractionText.instance.SetText(pickupText + " " + interactionKey.ToString());
        }

        public void OnInteractExit()
        {
            
        }
        public void SetCanInteract(bool interact)
        {
            this.canInteract = interact;
        }
    }
}

