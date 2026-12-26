using UnityEngine;

/// <summary>Audio is intentionally disabled for the Javanrud driving game.</summary>
public class DrivingAudioManager : MonoBehaviour
{
    private void Awake()
    {
        AudioListener.volume = 0f;
        AudioListener.pause = true;
        AudioSource[] sources = FindObjectsOfType<AudioSource>(true);
        foreach (AudioSource source in sources)
        {
            source.Stop();
            source.mute = true;
            source.enabled = false;
        }
    }

    private void LateUpdate()
    {
        AudioListener.volume = 0f;
        AudioListener.pause = true;
    }
}
