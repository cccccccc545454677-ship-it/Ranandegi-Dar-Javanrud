using UnityEngine;

/// <summary>
/// Applies a clear daytime presentation and configurable quality settings.
/// This improves scene lighting/shadows but does not create detailed city assets.
/// Attach to an active object in the gameplay scene and assign a directional sun.
/// </summary>
public class JavanrudGraphicsEnvironment : MonoBehaviour
{
    [Header("Lighting")]
    [SerializeField] private Light sun;
    [SerializeField] private Color daylightColor = new Color(1f, 0.96f, 0.86f, 1f);
    [SerializeField, Range(0f, 2f)] private float sunIntensity = 1.15f;
    [SerializeField] private Vector3 sunRotation = new Vector3(48f, -32f, 0f);

    [Header("Environment")]
    [SerializeField] private Color ambientColor = new Color(0.55f, 0.62f, 0.72f, 1f);
    [SerializeField, Range(0f, 2f)] private float ambientIntensity = 1f;
    [SerializeField] private bool useClearDaytime = true;
    [SerializeField] private bool enableFog = false;

    [Header("Rendering quality")]
    [SerializeField] private int targetQualityLevel = 2;
    [SerializeField, Range(0, 4)] private int antiAliasing = 2;
    [SerializeField, Range(0, 4)] private int pixelLightCount = 4;
    [SerializeField] private ShadowQuality shadowQuality = ShadowQuality.All;
    [SerializeField, Range(0f, 200f)] private float shadowDistance = 100f;

    private void Awake()
    {
        ApplyEnvironment();
    }

    public void ApplyEnvironment()
    {
        if (useClearDaytime)
        {
            RenderSettings.fog = enableFog;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = ambientColor;
            RenderSettings.ambientIntensity = ambientIntensity;

            if (sun != null)
            {
                sun.transform.rotation = Quaternion.Euler(sunRotation);
                sun.color = daylightColor;
                sun.intensity = sunIntensity;
                sun.shadows = shadowQuality == ShadowQuality.Disable
                    ? LightShadows.None : LightShadows.Soft;
            }
        }

        if (QualitySettings.names.Length > 0)
            QualitySettings.SetQualityLevel(
                Mathf.Clamp(targetQualityLevel, 0, QualitySettings.names.Length - 1), true);

        QualitySettings.antiAliasing = antiAliasing;
        QualitySettings.pixelLightCount = pixelLightCount;
        QualitySettings.shadows = shadowQuality;
        QualitySettings.shadowDistance = shadowDistance;
    }

    public void SetLowQuality()
    {
        QualitySettings.SetQualityLevel(0, true);
        QualitySettings.antiAliasing = 0;
        QualitySettings.shadowDistance = 35f;
    }

    public void SetMediumQuality()
    {
        QualitySettings.SetQualityLevel(Mathf.Min(2, QualitySettings.names.Length - 1), true);
        QualitySettings.antiAliasing = 2;
        QualitySettings.shadowDistance = 75f;
    }

    public void SetHighQuality()
    {
        QualitySettings.SetQualityLevel(QualitySettings.names.Length - 1, true);
        QualitySettings.antiAliasing = 4;
        QualitySettings.shadowDistance = 150f;
    }
}
