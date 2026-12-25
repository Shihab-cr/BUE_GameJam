using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;
using AZE.AdvancedFirstPerson;

public class UIPaperUnfold : MonoBehaviour
{
    [Header("Scale Settings")]
    [Tooltip("Scale the paper starts at the instant it appears.")]
    [SerializeField] private Vector3 startScale = new Vector3(0.35f, 0.35f, 1f);
    [Tooltip("Final resting scale of the paper.")]
    [SerializeField] private Vector3 targetScale = Vector3.one;

    [Header("Timing & Easing")]
    [Tooltip("With OutExpo, most of the growth happens immediately and the rest slows down dramatically.")]
    [SerializeField] private float unfoldDuration = 0.75f;
    [SerializeField] private Ease unfoldEase = Ease.OutExpo;
    [SerializeField] private bool playOnEnable = true;

    [Header("Close Settings")]
    [SerializeField] private KeyCode closeKey = KeyCode.Escape;
    [SerializeField] private float closeDuration = 0.2f;
    [SerializeField] private Ease closeEase = Ease.InQuad;
    [SerializeField] private bool unlockCursorWhileOpen = true;

    [Header("Player Lock References")]
    [SerializeField] private PlayerMovementStateMachine playerMovement;
    [SerializeField] private PlayerInputHandler playerInput;
    [Tooltip("Auto-detected if left empty, or drag your AZE camera look script here.")]
    [SerializeField] private MonoBehaviour playerCameraScript;

    [Header("Events")]
    public UnityEvent OnUnfoldComplete;
    public UnityEvent OnClosed;

    private RectTransform rectTransform;
    private Camera mainCamera;
    private Quaternion lockedPlayerRotation;
    private Quaternion lockedCameraRotation;
    private bool isClosing;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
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
        isClosing = false;

        LockPlayer();

        if (playOnEnable)
        {
            Unfold();
        }
    }

    private void OnDisable()
    {
        if (rectTransform != null)
        {
            rectTransform.DOKill();
        }

        UnlockPlayer();
    }

    private void Update()
    {
        if (!isClosing && Input.GetKeyDown(closeKey))
        {
            FoldAndClose();
        }
    }

    private void LateUpdate()
    {
        // Keep player and camera fixed at the exact angle they were in when the note opened
        if (playerMovement != null)
            playerMovement.transform.rotation = lockedPlayerRotation;

        if (mainCamera != null)
            mainCamera.transform.rotation = lockedCameraRotation;
    }

    private void LockPlayer()
    {
        if (playerMovement != null)
        {
            lockedPlayerRotation = playerMovement.transform.rotation;
            playerMovement.CurrentMoveVelocity = Vector3.zero;
            playerMovement.VerticalVelocity = 0f;
            playerMovement.enabled = false;
        }

        if (mainCamera != null)
        {
            lockedCameraRotation = mainCamera.transform.rotation;
        }

        if (playerInput != null)
            playerInput.enabled = false;

        if (playerCameraScript != null)
            playerCameraScript.enabled = false;

        if (unlockCursorWhileOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    private void UnlockPlayer()
    {
        if (playerMovement != null)
            playerMovement.enabled = true;

        if (playerInput != null)
            playerInput.enabled = true;

        if (playerCameraScript != null)
            playerCameraScript.enabled = true;

        if (unlockCursorWhileOpen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void Unfold()
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        isClosing = false;

        rectTransform.DOKill();
        rectTransform.localScale = startScale;

        rectTransform.DOScale(targetScale, unfoldDuration)
            .SetEase(unfoldEase)
            .SetUpdate(true)
            .OnComplete(() => OnUnfoldComplete?.Invoke());
    }

    public void FoldAndClose()
    {
        if (isClosing) return;
        isClosing = true;

        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();

        rectTransform.DOKill();
        rectTransform.DOScale(startScale, closeDuration)
            .SetEase(closeEase)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                OnClosed?.Invoke();
                gameObject.SetActive(false);
            });
    }
}