using UnityEngine;

/// <summary>
/// Enables vehicle engine sounds and environmental ambience.
/// Background music is intentionally disabled.
/// </summary>
public class DrivingAudioManager : MonoBehaviour
{
    [Header("Audio sources")]
    public AudioSource engineSource;
    public AudioSource environmentSource;

    [Header("Optional clips")]
    public AudioClip engineClip;
    public AudioClip cityAmbience;

    [Header("Vehicle")]
    public Rigidbody vehicleBody;

    [Header("Engine sound settings")]
    [SerializeField] private float minEnginePitch = 0.8f;
    [SerializeField] private float maxEnginePitch = 1.8f;
    [SerializeField] private float maxEngineSpeedKph = 180f;

    private void Awake()
    {
        AudioListener.volume = 1f;

        if (engineSource != null)
        {
            if (engineClip != null) engineSource.clip = engineClip;
            engineSource.loop = true;
            engineSource.mute = false;
            engineSource.volume = 1f;
            if (engineSource.clip != null && !engineSource.isPlaying)
                engineSource.Play();
        }

        if (environmentSource != null)
        {
            if (cityAmbience != null) environmentSource.clip = cityAmbience;
            environmentSource.loop = true;
            environmentSource.mute = false;
            environmentSource.volume = 0.65f;
            if (environmentSource.clip != null && !environmentSource.isPlaying)
                environmentSource.Play();
        }
    }

    private void Update()
    {
        AudioListener.volume = 1f;

        if (engineSource != null && vehicleBody != null)
        {
            float speedKph = vehicleBody.velocity.magnitude * 3.6f;
            float normalizedSpeed = Mathf.Clamp01(speedKph / Mathf.Max(1f, maxEngineSpeedKph));
            engineSource.pitch = Mathf.Lerp(minEnginePitch, maxEnginePitch, normalizedSpeed);
        }
    }
}