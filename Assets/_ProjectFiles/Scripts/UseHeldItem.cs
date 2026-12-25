using UnityEngine;
using UnityEngine.Events;

namespace EJETAGame
{
    public class UseHeldItem : MonoBehaviour
    {
        [SerializeField] private KeyCode useKey = KeyCode.F;
        [SerializeField] private PlayerCarryController playerCarryController;
        public UnityEvent OnHeldItemUsed;

        private bool wasHeldLastFrame;

        private void Start()
        {
            if (playerCarryController == null)
            {
                playerCarryController = FindFirstObjectByType<PlayerCarryController>();
            }
        }

        private void Update()
        {
            if (playerCarryController == null) return;

            bool isHeldNow = playerCarryController.GetCurrentItemObject() == gameObject;

            if (isHeldNow && wasHeldLastFrame && Input.GetKeyDown(useKey))
            {
                OnHeldItemUsed?.Invoke();
            }

            wasHeldLastFrame = isHeldNow;
        }
    }
}