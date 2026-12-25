namespace EJETAGame
{
    using AZE.AdvancedFirstPerson;
    using UnityEngine;
    using UnityEngine.Events;
    using UnityEngine.InputSystem;

    public class MemoryInteractionLogic : MonoBehaviour, IInteractable
    {
        [SerializeField] private MemoryFragmentSO memoryFragmentSO;
        [SerializeField] private KeyCode interactionBinding = KeyCode.E;
        [SerializeField] private string interactionMessage = "Pickup memory";
        [SerializeField] private bool useDialogue = true;
        public UnityEvent OnInteractingWithMemoryShard;

        private void Start()
        {
            gameObject.layer = LayerMask.NameToLayer("Default");
        }
        public void Interact()
        {
            if (Input.GetKeyDown(interactionBinding))
            {
                gameObject.layer = LayerMask.NameToLayer("Default");
                InteractionText.instance.textAppear.gameObject.SetActive(false);
                if (memoryFragmentSO != null)
                {
                    if(useDialogue) DialogueManager.Instance.PlayDialogue(memoryFragmentSO);
                    OnInteractingWithMemoryShard?.Invoke();
                    this.enabled = false;
                }
                else
                {
                    Debug.LogError("memoryFragmentSO is null");
                }
            }
        }

        public void OnInteractEnter()
        {
            InteractionText.instance.SetText($"[{interactionBinding}] {interactionMessage}");
        }

        public void OnInteractExit()
        {
        }
        public void EnableInteractionWithMemory()
        {
            gameObject.layer = LayerMask.NameToLayer("Interactable");
        }
        /*
        private MonoBehaviour FindCameraLookScript()
        {
            if (playerMovement == null) return null;

            foreach (var script in playerMovement.GetComponentsInChildren<MonoBehaviour>())
            {
                if (script == null || script == playerMovement || script == playerInput) continue;
                string typeName = script.GetType().Name;
                if (typeName.Contains("Look") || typeName.Contains("Camera"))
                    return script;
            }
            return null;
        }*/
    }
}

