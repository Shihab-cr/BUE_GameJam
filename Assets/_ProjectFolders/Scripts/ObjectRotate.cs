using UnityEngine;
using AZE.AdvancedFirstPerson;
using UnityEngine.Events;

public class ObjectRotate : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private KeyCode closeObjectRotateBinding = KeyCode.Escape;

    [Header("Inspection Transform")]
    [Tooltip("Child of Main Camera where the item sits while inspecting.")]
    [SerializeField] private Transform inspectTransform;

    [Header("Player Lock References")]
    [SerializeField] private PlayerMovementStateMachine playerMovement;
    [SerializeField] private PlayerInputHandler playerInput;
    [Tooltip("Auto-detected if left empty, or drag your AZE camera look script here.")]
    [SerializeField] private MonoBehaviour playerCameraScript;
    public UnityEvent OnPressingEscape;
    private Camera mainCamera;
    private Transform originalParent;
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;

    private Quaternion lockedPlayerRotation;
    private Quaternion lockedCameraRotation;

    private void Awake()
    {
        mainCamera = Camera.main;

        if (playerMovement == null)
            playerMovement = FindFirstObjectByType<PlayerMovementStateMachine>();

        if (playerInput == null)
            playerInput = FindFirstObjectByType<PlayerInputHandler>();

        if (playerCameraScript == null)
            playerCameraScript = FindCameraLookScript();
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

    private void OnEnable()
    {
        if (mainCamera == null) mainCamera = Camera.main;

        // 1. Save current hand transform state
        originalParent = transform.parent;
        originalLocalPosition = transform.localPosition;
        originalLocalRotation = transform.localRotation;

        // 2. Capture exact player & camera rotations to lock them
        if (playerMovement != null)
            lockedPlayerRotation = playerMovement.transform.rotation;

        if (mainCamera != null)
            lockedCameraRotation = mainCamera.transform.rotation;

        // 3. Move item directly in front of the camera
        if (inspectTransform != null)
        {
            transform.SetParent(inspectTransform);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        // 4. Stop CharacterController movement and disable movement/input/look scripts
        if (playerMovement != null)
        {
            playerMovement.CurrentMoveVelocity = Vector3.zero;
            playerMovement.VerticalVelocity = 0f;
            playerMovement.enabled = false;
        }

        if (playerInput != null)
            playerInput.enabled = false;

        if (playerCameraScript != null)
            playerCameraScript.enabled = false;

        // 5. Unlock and show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnDisable()
    {
        // 1. Re-enable movement, input, and camera look scripts
        if (playerMovement != null)
            playerMovement.enabled = true;

        if (playerInput != null)
            playerInput.enabled = true;

        if (playerCameraScript != null)
            playerCameraScript.enabled = true;

        // 2. Re-lock and hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 3. Safely reparent back to hand if scene/parents are still active
        if (gameObject.scene.isLoaded && (transform.parent == null || transform.parent.gameObject.activeInHierarchy))
        {
            if (originalParent == null || originalParent.gameObject.activeInHierarchy)
            {
                transform.SetParent(originalParent);
                transform.localPosition = originalLocalPosition;
                transform.localRotation = originalLocalRotation;
            }
        }
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            InputRotation();
        }

        if (Input.GetKeyDown(closeObjectRotateBinding))
        {
            this.enabled = false;
            OnPressingEscape?.Invoke();
        }
    }

    private void LateUpdate()
    {
        // Keep player and camera fixed at the exact angle they were in when inspection opened
        if (playerMovement != null)
            playerMovement.transform.rotation = lockedPlayerRotation;

        if (mainCamera != null)
            mainCamera.transform.rotation = lockedCameraRotation;
    }

    private void InputRotation()
    {
        if (mainCamera == null) return;

        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;

        transform.Rotate(mainCamera.transform.up, -mouseX, Space.World);
        transform.Rotate(mainCamera.transform.right, mouseY, Space.World);
    }
}