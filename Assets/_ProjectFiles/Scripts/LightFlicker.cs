using System.Collections;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    [Header("Light Reference")]
    [Tooltip("Auto-detected on this object or its children if left empty.")]
    [SerializeField] private Light targetLight;

    [Header("Subtle Hum (Perlin Noise)")]
    [SerializeField] private float minIntensity = 0.75f;
    [SerializeField] private float maxIntensity = 1.25f;
    [SerializeField] private float noiseSpeed = 8f;

    [Header("Sudden Sputter Bursts")]
    [SerializeField] private bool enableSputters = true;
    [SerializeField] private float minTimeBetweenSputters = 2.5f;
    [SerializeField] private float maxTimeBetweenSputters = 8f;
    [SerializeField] private int minFlickersPerBurst = 2;
    [SerializeField] private int maxFlickersPerBurst = 5;
    [SerializeField] private float sputterSpeed = 0.06f;

    [Header("Optional Bulb Mesh & Audio")]
    [Tooltip("Assign the lamp bulb's MeshRenderer if its material uses Emission.")]
    [SerializeField] private Renderer bulbRenderer;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] flickerSounds;

    private float noiseSeed;
    private float baseIntensity;
    private Material bulbMaterial;
    private Color baseEmissionColor;
    private bool isSputtering;

    private void Awake()
    {
        if (targetLight == null)
            targetLight = GetComponentInChildren<Light>();

        if (targetLight != null)
            baseIntensity = targetLight.intensity > 0f ? targetLight.intensity : maxIntensity;

        noiseSeed = Random.Range(0f, 100f);

        if (bulbRenderer != null)
        {
            bulbMaterial = bulbRenderer.material;
            if (bulbMaterial.HasProperty("_EmissionColor"))
            {
                baseEmissionColor = bulbMaterial.GetColor("_EmissionColor");
            }
        }
    }

    private void OnEnable()
    {
        if (enableSputters)
        {
            StartCoroutine(SputterRoutine());
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        isSputtering = false;
    }

    private void Update()
    {
        if (targetLight == null || isSputtering) return;

        float noise = Mathf.PerlinNoise(noiseSeed, Time.time * noiseSpeed);
        float intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        ApplyIntensity(intensity);
    }

    private IEnumerator SputterRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minTimeBetweenSputters, maxTimeBetweenSputters);
            yield return new WaitForSeconds(waitTime);

            yield return StartCoroutine(DoSputterBurst());
        }
    }

    private IEnumerator DoSputterBurst()
    {
        isSputtering = true;
        int flickers = Random.Range(minFlickersPerBurst, maxFlickersPerBurst + 1);

        PlayFlickerSound();

        for (int i = 0; i < flickers; i++)
        {
            // Drop near zero
            ApplyIntensity(Random.Range(0f, minIntensity * 0.2f));
            yield return new WaitForSeconds(Random.Range(sputterSpeed * 0.5f, sputterSpeed * 1.5f));

            // Snap back up
            ApplyIntensity(maxIntensity);
            yield return new WaitForSeconds(Random.Range(sputterSpeed * 0.5f, sputterSpeed * 1.5f));
        }

        isSputtering = false;
    }

    private void ApplyIntensity(float intensity)
    {
        targetLight.intensity = intensity;

        if (bulbMaterial != null && bulbMaterial.HasProperty("_EmissionColor"))
        {
            float ratio = baseIntensity > 0f ? intensity / baseIntensity : 0f;
            bulbMaterial.SetColor("_EmissionColor", baseEmissionColor * ratio);
        }
    }

    private void PlayFlickerSound()
    {
        if (audioSource == null || flickerSounds == null || flickerSounds.Length == 0) return;

        AudioClip clip = flickerSounds[Random.Range(0, flickerSounds.Length)];
        audioSource.pitch = Random.Range(0.9f, 1.1f);
        audioSource.PlayOneShot(clip);
    }

    /// <summary>
    /// Can be called from any UnityEvent (e.g., trigger zone or puzzle event) for an on-cue scare.
    /// </summary>
    public void TriggerBurst()
    {
        if (!gameObject.activeInHierarchy || isSputtering) return;
        StartCoroutine(DoSputterBurst());
    }
}