using UnityEngine;

/// <summary>Silences all game audio and music, as requested for this project.</summary>
public class JavanrudAudioSilencer : MonoBehaviour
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
