using UnityEngine;

/// <summary>Applies conservative Android performance defaults with device-aware quality.</summary>
public class JavanrudMobileOptimizer : MonoBehaviour
{
    [SerializeField] private int targetFrameRate = 60;
    [SerializeField] private bool chooseQualityByDevice = true;
    [SerializeField] private int lowMemoryMegabytes = 3000;

    private void Awake()
    {
        Application.targetFrameRate = targetFrameRate;
        QualitySettings.vSyncCount = 0;
        QualitySettings.streamingMipmapsActive = true;
        QualitySettings.streamingMipmapsMemoryBudget = 256f;
    }

    private void Start()
    {
        // Run after the graphics environment's Awake so device limits take priority.
        if (chooseQualityByDevice) ApplyDeviceProfile();
    }

    public void ApplyDeviceProfile()
    {
        bool low = SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize < lowMemoryMegabytes;
        int level = low ? 0 : (SystemInfo.systemMemorySize >= 6000 ? 2 : 1);
        if (QualitySettings.names.Length > 0)
            QualitySettings.SetQualityLevel(Mathf.Clamp(level, 0, QualitySettings.names.Length - 1), true);
        QualitySettings.antiAliasing = low ? 0 : 2;
        QualitySettings.shadowDistance = low ? 25f : 65f;
        QualitySettings.pixelLightCount = low ? 1 : 2;
        QualitySettings.lodBias = low ? .7f : 1f;
        QualitySettings.maximumLODLevel = low ? 1 : 0;
    }

    public void SetBatteryFriendlyMode()
    {
        Application.targetFrameRate = 30;
        QualitySettings.antiAliasing = 0;
        QualitySettings.shadowDistance = 25f;
        QualitySettings.pixelLightCount = 1;
    }

    public void SetPerformanceMode()
    {
        Application.targetFrameRate = 60;
        QualitySettings.antiAliasing = 2;
        QualitySettings.shadowDistance = 65f;
        QualitySettings.pixelLightCount = 2;
    }
}
