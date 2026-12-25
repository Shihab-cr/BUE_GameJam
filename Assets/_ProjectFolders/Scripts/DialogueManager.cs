using System;
using System.Threading.Tasks;
using AZE.AdvancedFirstPerson;
using EJETAGame;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    public UnityEvent OnComplete;

    [SerializeField] private TextMeshProUGUI speakerNameText;
    [SerializeField] private TextMeshProUGUI sentenceText;
    [SerializeField] private AudioSource audioSource;
    [Header("Typing Speed")]
    [SerializeField] private int letterPerSecond = 20;

    [SerializeField] private PlayerManager playerManager;
    


    private bool isTyping = false;
    private bool isSkipping = false;
    private bool ready = false;

    private void Awake() {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(gameObject);
    }
    private void Start()
    {
        if (playerManager == null)
        {
            GameObject playerGameObject = GameObject.FindGameObjectWithTag("Player");
            if (playerGameObject != null)
            {
                playerManager = playerGameObject.GetComponent<PlayerManager>();
            }
        }
    }
    private void Update() {
        if (Input.GetKeyDown(KeyCode.Space)) {
            if (!isTyping) ready = true;
            else isSkipping = true;
        }
    }

    public async void PlayDialogue(MemoryFragmentSO fragment) {
        if(sentenceText.IsActive() == false) sentenceText.gameObject.SetActive(true);
        if(speakerNameText.IsActive() == false) speakerNameText.gameObject.SetActive(true);
        if (playerManager != null) playerManager.LockPlayer();

        for (int i = 0; i < fragment.Length; i++) {
            await PlayDialogue(fragment[i]);
            while (!ready) await Awaitable.NextFrameAsync();
            ready = false;
        }

        if (playerManager != null) playerManager.ReleasePlayer();
        if (sentenceText.IsActive() == true) sentenceText.gameObject.SetActive(false);
        if (speakerNameText.IsActive() == true) speakerNameText.gameObject.SetActive(false);
        OnComplete?.Invoke();
    }
    public async Task PlayDialogue(DialogueSO dialogue) {
        if(speakerNameText.IsActive() == false) speakerNameText.gameObject.SetActive(true);
        speakerNameText.SetText(dialogue.SpeakerName);
        if (dialogue.Clip != null) PlayAudio(dialogue.Clip);
        await TypeSentence(dialogue.Sentence);
    }
    private async Task TypeSentence(string sentence) {
        isTyping = true;
        if(sentenceText.IsActive() == false) sentenceText.gameObject.SetActive(true);
        sentenceText.SetText(sentence);
        for (int i = 0; i < sentence.Length; i++) {
            if (isSkipping) break;
            sentenceText.maxVisibleCharacters = i;
            await Awaitable.WaitForSecondsAsync(1 / letterPerSecond);
        }
        sentenceText.maxVisibleCharacters = sentence.Length;
        isTyping = false;
    }
    private void PlayAudio(AudioClip clip) {
        if (audioSource == null) return;
        audioSource.clip = clip;
        audioSource.Play();
    }
}
