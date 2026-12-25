using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [SerializeField] private float pitchVariation = 0.1f;
    [SerializeField] private AudioClip hoverSFX;
    [SerializeField] private AudioClip[] clickSFX;
    [SerializeField] private AudioClip correctSFX;
    [SerializeField] private AudioClip wrongSFX;

    private Stack<AudioSource> audioSourcePool = new Stack<AudioSource>();

    public void PlayHoverSound() {
        PlaySound(hoverSFX);
    }
    public void PlayClickSound() {
        PlaySound(clickSFX[Random.Range(0, clickSFX.Length)]);
    }
    public void PlayCorrectSound() {
        PlaySound(correctSFX);
    }
    public void PlayWrongSound() {
        PlaySound(wrongSFX);
    }

    #region SFX Backend

    private void Awake() {
        if (Instance == null) Instance = this;
        else if (Instance != this) Destroy(gameObject);
    }
    private void PlaySound(AudioClip clip) {
        AudioSource audioSource = GetFromPool();
        audioSource.clip = clip;
        audioSource.pitch = Random.Range(1.0f - pitchVariation, 1.0f + pitchVariation);
        audioSource.Play();
        WaitForSound(audioSource);
    }
    private AudioSource GetFromPool() {
        if (audioSourcePool.Count > 0) {
            return audioSourcePool.Pop();
        } else {
            GameObject newAudioSourceObject = new GameObject("PooledAudioSource");
            newAudioSourceObject.transform.SetParent(transform);
            AudioSource newAudioSource = newAudioSourceObject.AddComponent<AudioSource>();
            newAudioSource.playOnAwake = false;
            return newAudioSource;
        }
    }
    private void ReturnToPool(AudioSource audioSource) {
        audioSource.Stop();
        audioSource.clip = null;
        audioSourcePool.Push(audioSource);
    }
    private async void WaitForSound(AudioSource audioSource) {
        await Awaitable.WaitForSecondsAsync(audioSource.clip.length);
        ReturnToPool(audioSource);
    }
    #endregion
}
