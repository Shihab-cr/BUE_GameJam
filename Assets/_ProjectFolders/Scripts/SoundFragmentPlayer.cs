using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SoundFragmentPlayer : MonoBehaviour
{
    [SerializeField] private Slider slider;
    private AudioSource audioSource;

    private void Awake() {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) {
            Debug.LogError("AudioSource component is missing on this GameObject.");
        }
    }

    public void PlayFragment() {
        if (audioSource != null) {
            audioSource.Play();
            DOVirtual.Float(0, 1, audioSource.clip.length, value => {
                slider.value = value;
                });
        }
    }
}