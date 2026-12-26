using UnityEngine;

/// <summary>All game audio, including engine and ambient music, is muted.</summary>
public class DrivingAudioManager : MonoBehaviour
{
    public AudioSource engineSource;
    public AudioSource environmentSource;
    public AudioClip engineClip;
    public AudioClip cityAmbience;
    public Rigidbody vehicleBody;

    private void Awake()
    {
        AudioListener.volume = 0f;
        MuteAndStop(engineSource);
        MuteAndStop(environmentSource);
    }

    private void Start()
    {
        MuteAndStop(engineSource);
        MuteAndStop(environmentSource);
    }

    private void Update()
    {
        AudioListener.volume = 0f;
        MuteAndStop(engineSource);
        MuteAndStop(environmentSource);
    }

    private static void MuteAndStop(AudioSource source)
    {
        if (source == null) return;
        source.Stop();
        source.mute = true;
        source.volume = 0f;
    }
}