using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightFlickerScript : MonoBehaviour
{
    [Header("Light Reference (Assign Light or Light2D)")]
    [SerializeField] private Light targetLight3D;

    [Header("Base & Flicker Intensity")]
    [SerializeField] private float baseIntensity = 2.0f;
    [SerializeField] private float minIntensity = 0.2f;
    [SerializeField] private float maxIntensity = 2.4f;

    [Header("Organic Jitter (Perlin Noise)")]
    [SerializeField] private float noiseSpeed = 12f;
    [SerializeField] private float noiseStrength = 0.25f;

    [Header("Horror Stutters & Blackouts")]
    [SerializeField] private bool enableStutters = true;
    [SerializeField] private Vector2 stutterIntervalRange = new Vector2(1.5f, 5.5f);
    [SerializeField] private Vector2Int stutterBurstsRange = new Vector2Int(2, 6);
    [SerializeField] private Vector2 burstDurationRange = new Vector2(0.03f, 0.12f);
    [SerializeField][Range(0f, 1f)] private float blackoutChance = 0.25f;
    [SerializeField] private Vector2 blackoutDurationRange = new Vector2(0.15f, 0.75f);

    [Header("Optional Audio")]
    [SerializeField] private AudioSource buzzAudioSource;

    private float noiseSeed;
    private float stutterTimer;
    private float burstTimer;
    private int remainingBursts;
    private bool inBurst;
    private bool inBlackout;
    private float blackoutTimer;

    private void Awake() {
        if (targetLight3D == null)
            targetLight3D = GetComponent<Light>();

        noiseSeed = Random.Range(0f, 1000f);
        ResetStutterTimer();
    }

    private void OnEnable() {
        ResetStutterTimer();
    }

    private void Update() {
        float dt = Time.deltaTime;

        // 1. Handle full blackout drops (e.g., dying bulb / presence spike)
        if (inBlackout) {
            blackoutTimer -= dt;
            SetIntensity(0f);

            if (blackoutTimer <= 0f) {
                inBlackout = false;
                ResetStutterTimer();
            }
            return;
        }

        // 2. Schedule rapid stutters
        if (enableStutters && !inBurst) {
            stutterTimer -= dt;
            if (stutterTimer <= 0f) {
                if (Random.value < blackoutChance) {
                    inBlackout = true;
                    blackoutTimer = Random.Range(blackoutDurationRange.x, blackoutDurationRange.y);
                    SetIntensity(0f);
                    return;
                }

                inBurst = true;
                remainingBursts = Random.Range(stutterBurstsRange.x, stutterBurstsRange.y + 1);
                burstTimer = 0f;
            }
        }

        // 3. Execute rapid on/off or dip bursts
        if (inBurst) {
            burstTimer -= dt;
            if (burstTimer <= 0f) {
                if (remainingBursts <= 0) {
                    inBurst = false;
                    ResetStutterTimer();
                } else {
                    remainingBursts--;
                    burstTimer = Random.Range(burstDurationRange.x, burstDurationRange.y);
                    // Alternate between dim/off and bright spike
                    float burstIntensity = (remainingBursts % 2 == 0)
                        ? Random.Range(0f, minIntensity)
                        : Random.Range(baseIntensity * 0.8f, maxIntensity);
                    SetIntensity(Mathf.Clamp(burstIntensity, 0f, maxIntensity));
                    return;
                }
            }
        }

        // 4. Continuous subtle Perlin noise flicker
        float perlin = Mathf.PerlinNoise(noiseSeed, Time.time * noiseSpeed);
        float centeredNoise = (perlin - 0.5f) * 2f; // Range: -1 to +1
        float finalIntensity = baseIntensity + (centeredNoise * noiseStrength * baseIntensity);
        finalIntensity = Mathf.Clamp(finalIntensity, minIntensity, maxIntensity);

        SetIntensity(finalIntensity);
    }

    private void ResetStutterTimer() {
        stutterTimer = Random.Range(stutterIntervalRange.x, stutterIntervalRange.y);
    }

    private void SetIntensity(float value) {
        if (targetLight3D != null)
            targetLight3D.intensity = value;

        if (buzzAudioSource != null && buzzAudioSource.isPlaying) {
            // Subtle volume dip when light drops low
            float normalized = maxIntensity > 0.001f ? Mathf.Clamp01(value / maxIntensity) : 0f;
            buzzAudioSource.volume = Mathf.Lerp(0.15f, 0.6f, normalized);
        }
    }

    // Optional public hooks for narrative/horror triggers
    public void TriggerBlackout(float duration) {
        inBurst = false;
        inBlackout = true;
        blackoutTimer = duration;
        SetIntensity(0f);
    }

    public void SetFlickerActive(bool active) {
        enableStutters = active;
        if (!active) {
            inBurst = false;
            inBlackout = false;
            SetIntensity(baseIntensity);
        }
    }
}
