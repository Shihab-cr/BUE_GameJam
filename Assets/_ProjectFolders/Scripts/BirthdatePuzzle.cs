using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BirthdatePuzzle : MonoBehaviour
{
    private const int correctDay = 14;
    private const int correctMonth = 5; // June is 5 because we are using 0-based index

    public event Action<bool> OnPuzzleCompleted;

    [SerializeField] private TMP_InputField dayInputField;
    [SerializeField] private TMP_Dropdown monthDropdown;

    [SerializeField] private GameObject correctFeedback;
    [SerializeField] private GameObject wrongFeedback;
    [SerializeField] private TextMeshProUGUI attemptsText;
    [SerializeField] private Button confirmButton;
    private int attempts = 0;


    private void PlaySFX(bool obj) {
        if (obj) {
            SFXManager.Instance.PlayCorrectSound();
        } else {
            SFXManager.Instance.PlayWrongSound();
        }
    }

    public void CheckAnswer() {
        if (dayInputField == null || monthDropdown == null) {
            Debug.LogError("Input fields are not assigned.");
            return;
        }

        int day = dayInputField.text == "" ? 0 : int.Parse(dayInputField.text);
        int month = monthDropdown.value;

        if (day == correctDay && month == correctMonth) {
            correctFeedback.SetActive(true);
            wrongFeedback.SetActive(false);
            Invoke(nameof(HideTerminal), 2f);
            PlaySFX(true);
            OnPuzzleCompleted?.Invoke(true);
        } else {
            attempts++;
            attemptsText.SetText($"Attempts: {attempts}/3");
            if (wrongFeedback.activeInHierarchy) wrongFeedback.GetComponent<UIAnimation>().Redo();
            else wrongFeedback.SetActive(true);
            PlaySFX(false);
            if (attempts >= 3) {
                OnPuzzleCompleted?.Invoke(false);
                Invoke(nameof(HideTerminal), 2f);
                confirmButton.interactable = false;
            }
        }
    }
    private void HideTerminal() {
        gameObject.SetActive(false);
    }
}
