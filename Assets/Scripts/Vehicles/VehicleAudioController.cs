using UnityEngine;

/// <summary>Optional vehicle sounds: assign real clips in the Unity Inspector.</summary>
[RequireComponent(typeof(CarDriveController))]
public class VehicleAudioController : MonoBehaviour
{
    [Header("Optional audio clips")]
    public AudioClip hornClip;
    public AudioClip engineClip;
    public AudioClip brakeClip;
    public AudioClip crashClip;

    [Header("Audio sources")]
    [SerializeField] private AudioSource engineSource;
    [SerializeField] private AudioSource effectsSource;
    [SerializeField] private AudioSource hornSource;
    [SerializeField] private float collisionSoundThreshold = 4f;

    private CarDriveController drive;
    private bool wasBraking;

    private void Awake()
    {
        drive = GetComponent<CarDriveController>();
        engineSource = CreateSource(engineSource, "EngineAudio", true);
        effectsSource = CreateSource(effectsSource, "VehicleEffectsAudio", false);
        hornSource = CreateSource(hornSource, "HornAudio", false);
        if (engineClip != null) { engineSource.clip = engineClip; engineSource.Play(); }
    }

    private AudioSource CreateSource(AudioSource existing, string sourceName, bool loop)
    {
        if (existing == null)
        {
            GameObject child = new GameObject(sourceName);
            child.transform.SetParent(transform, false);
            existing = child.AddComponent<AudioSource>();
        }
        existing.playOnAwake = false;
        existing.loop = loop;
        existing.spatialBlend = 1f;
        existing.rolloffMode = AudioRolloffMode.Logarithmic;
        existing.maxDistance = 65f;
        return existing;
    }

    private void Update()
    {
        if (drive == null) return;
        if (engineSource != null && engineSource.clip != null)
        {
            if (!engineSource.isPlaying) engineSource.Play();
            engineSource.pitch = Mathf.Lerp(.85f, 1.8f, Mathf.Clamp01(drive.SpeedKph / 160f));
        }

        bool braking = drive.IsBraking;
        if (braking && !wasBraking && brakeClip != null && effectsSource != null)
            effectsSource.PlayOneShot(brakeClip);
        wasBraking = braking;

        if (Application.isEditor && Input.GetKeyDown(KeyCode.B)) PlayHorn();
    }

    public void PlayHorn()
    {
        if (hornClip != null && hornSource != null)
            hornSource.PlayOneShot(hornClip);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (crashClip == null || effectsSource == null || collision.relativeVelocity.magnitude < collisionSoundThreshold)
            return;
        effectsSource.PlayOneShot(crashClip);
    }
}
