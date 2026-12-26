using UnityEngine;
using UnityEngine.Events;

public class WorldDayNightCycle : MonoBehaviour
{
    [Range(0, 24)] public float timeOfDay = 12f;
    public float fullDayDurationMinutes = 20f;
    public Light sun;
    public UnityEvent<bool> onNightChanged;
    private bool wasNight;

    private void Update()
    {
        if (fullDayDurationMinutes > 0)
            timeOfDay = (timeOfDay + Time.deltaTime * 24f / (fullDayDurationMinutes * 60f)) % 24f;
        bool night = timeOfDay < 6f || timeOfDay >= 19f;
        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler((timeOfDay / 24f) * 360f - 90f, 170f, 0f);
            sun.intensity = night ? 0.05f : Mathf.Clamp01(Mathf.Sin(timeOfDay / 24f * Mathf.PI));
        }
        if (night != wasNight) { wasNight = night; onNightChanged?.Invoke(night); }
    }

    public void SetDay() { timeOfDay = 12f; }
    public void SetNight() { timeOfDay = 22f; }
}