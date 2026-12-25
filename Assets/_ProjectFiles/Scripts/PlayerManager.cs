using AZE.AdvancedFirstPerson;
using EJETAGame;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private AZE.AdvancedFirstPerson.PlayerMovementStateMachine playerMovement;
    [SerializeField] private Interactor playerInteractor;
    [SerializeField] private MonoBehaviour playerCameraScript;
    [SerializeField] private PlayerInputHandler playerInput;
    
    //private Camera mainCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //mainCamera = Camera.main;

        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovementStateMachine>();

        if (playerInput == null)
            playerInput = GetComponent<PlayerInputHandler>();

        if (playerCameraScript == null)
            playerCameraScript = FindCameraLookScript();

        if(playerInteractor==null)
            playerInteractor=GetComponent<Interactor>();
    }

    public void LockPlayer()
    {
        if (playerCameraScript != null) playerCameraScript.enabled = false;
        if(playerMovement != null) playerMovement.enabled = false;
        if(playerInteractor != null) playerInteractor.enabled = false;

    }
    public void ReleasePlayer()
    {
        if (playerCameraScript != null) playerCameraScript.enabled = true;
        if (playerMovement != null) playerMovement.enabled = true ;
        if (playerInteractor != null) playerInteractor.enabled = true;
    }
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
    }
}
