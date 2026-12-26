using UnityEngine;

/// <summary>
/// Prototype vehicle lights: press L in the Editor to toggle headlights.
/// Rear lights glow while braking. A mobile UI button can call ToggleHeadlights().
/// </summary>
public class VehicleLightsController : MonoBehaviour
{
    [SerializeField] private Light[] headlights;
    [SerializeField] private Light[] rearLights;
    [SerializeField] private CarDriveController driveController;
    [SerializeField] private bool headlightsOn;

    public bool HeadlightsOn => headlightsOn;

    private void Awake()
    {
        if (driveController == null) driveController = GetComponent<CarDriveController>();
        if (headlights == null || headlights.Length == 0)
            headlights = FindLights("Headlight_");
        if (rearLights == null || rearLights.Length == 0)
            rearLights = FindLights("TailLight_");
        ApplyHeadlights();
    }

    private void Update()
    {
        if (Application.isEditor && Input.GetKeyDown(KeyCode.L))
            ToggleHeadlights();

        bool braking = driveController != null && driveController.IsBraking;
        for (int i = 0; i < rearLights.Length; i++)
            if (rearLights[i] != null) rearLights[i].intensity = braking ? 12f : 3f;
    }

    public void ToggleHeadlights()
    {
        headlightsOn = !headlightsOn;
        ApplyHeadlights();
    }

    public void SetHeadlights(bool enabled)
    {
        headlightsOn = enabled;
        ApplyHeadlights();
    }

    private void ApplyHeadlights()
    {
        for (int i = 0; i < headlights.Length; i++)
            if (headlights[i] != null) headlights[i].enabled = headlightsOn;
    }

    private Light[] FindLights(string prefix)
    {
        Light[] all = GetComponentsInChildren<Light>(true);
        System.Collections.Generic.List<Light> found = new System.Collections.Generic.List<Light>();
        foreach (Light item in all)
            if (item.name.StartsWith(prefix)) found.Add(item);
        return found.ToArray();
    }
}
