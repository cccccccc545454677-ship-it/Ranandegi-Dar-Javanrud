using UnityEngine;

public class DrivingAudioManager : MonoBehaviour
{
    public AudioSource engineSource;
    public AudioSource environmentSource;
    public AudioClip engineClip;
    public AudioClip cityAmbience;
    [Range(0.5f, 2f)] public float pitchAtMaxSpeed = 1.6f;
    public Rigidbody vehicleBody;
    public float maxSpeed = 180f;

    private void Start()
    {
        if (engineSource != null && engineClip != null) { engineSource.clip = engineClip; engineSource.loop = true; engineSource.Play(); }
        if (environmentSource != null && cityAmbience != null) { environmentSource.clip = cityAmbience; environmentSource.loop = true; environmentSource.Play(); }
    }
    private void Update()
    {
        if (engineSource == null || vehicleBody == null) return;
        float speed = vehicleBody.velocity.magnitude * 3.6f;
        engineSource.pitch = Mathf.Lerp(0.7f, pitchAtMaxSpeed, Mathf.Clamp01(speed / Mathf.Max(1f, maxSpeed)));
        engineSource.volume = Mathf.Lerp(0.25f, 0.9f, Mathf.Clamp01(speed / Mathf.Max(1f, maxSpeed)));
    }
}