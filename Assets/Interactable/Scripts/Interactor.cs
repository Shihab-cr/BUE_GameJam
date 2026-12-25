
namespace EJETAGame
{
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using TMPro;
    using UnityEngine;

    public class Interactor : MonoBehaviour
    {
        [Tooltip("Assign the Player Camera transform here. Defaults to Camera.main if left empty.")]
        [SerializeField] private Transform interactorSource;
        [SerializeField] private float interactRange = 3f;
        [SerializeField] private float sphereCastRadius = 0.12f;
        [Tooltip("Exclude the Player layer so the cast doesn't hit your own capsule.")]
        [SerializeField] private LayerMask interactableLayer;

        private IInteractable currentInteractable;
        public GameObject detectedObject;

        private void Start()
        {
            if (interactorSource == null)
            {
                if (Camera.main != null)
                {
                    interactorSource = Camera.main.transform;
                }
                else
                {
                    Debug.LogError(gameObject.name + " doesn't have an interactorSource or Main Camera assigned!");
                }
            }
        }

        private void Update()
        {
            if (interactorSource == null) return;

            Ray r = new Ray(interactorSource.position, interactorSource.forward);
            if (Physics.SphereCast(r, sphereCastRadius, out RaycastHit hitInfo, interactRange, interactableLayer, QueryTriggerInteraction.Ignore))
            {
                detectedObject = hitInfo.collider.gameObject;
                IInteractable interactObj = detectedObject.GetComponentInParent<IInteractable>();

                if (interactObj != null)
                {
                    if (currentInteractable != interactObj)
                    {
                        if (currentInteractable != null)
                            currentInteractable.OnInteractExit();

                        currentInteractable = interactObj;
                        currentInteractable.OnInteractEnter();
                    }

                    InteractionText.instance.textAppear.gameObject.SetActive(true);
                    interactObj.Interact();
                    return;
                }
            }

            // Reset state when looking at non-interactable surfaces OR empty air
            detectedObject = null;
            if (currentInteractable != null)
            {
                currentInteractable.OnInteractExit();
                currentInteractable = null;
            }
            InteractionText.instance.textAppear.gameObject.SetActive(false);
        }
    }

}


