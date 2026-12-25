using System.Collections;
using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    [SerializeField] private AudioClip[] woodStepSound;
    [SerializeField] private AudioClip[] tileStepSound;
    private AudioSource audioSource;
    private bool isOnWood = true;
    private Coroutine stepSoundCoroutine;

    private void Awake() {
        audioSource = GetComponent<AudioSource>();
        stepSoundCoroutine = StartCoroutine(PlayStepSound());
    }
    private void OnDestroy() {
        if (stepSoundCoroutine != null) {
            StopCoroutine(stepSoundCoroutine);
        }
    }

    private IEnumerator PlayStepSound()
    {
        WaitForSeconds wait = new WaitForSeconds(0.25f);
        while (true) {
            AudioClip[] stepSounds = isOnWood ? woodStepSound : tileStepSound;
            int randomIndex = Random.Range(0, stepSounds.Length);
            AudioClip selectedClip = stepSounds[randomIndex];
            // Play the selected sound
            audioSource.clip = selectedClip;
            audioSource.Play();
            yield return wait;
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Wood")) {
            isOnWood = true;
        } else if (other.CompareTag("Tile")) {
            isOnWood = false;
        }
    }
}
