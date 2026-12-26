using UnityEngine;

/// <summary>Prototype headlights, brake lights, turn signals and hazard lights.</summary>
public class VehicleLightsController : MonoBehaviour
{
    [SerializeField] private Light[] headlights;
    [SerializeField] private Light[] rearLights;
    [SerializeField] private Light[] leftIndicators;
    [SerializeField] private Light[] rightIndicators;
    [SerializeField] private CarDriveController driveController;
    [SerializeField] private bool headlightsOn;
    [SerializeField] private float blinkInterval = 0.45f;

    private bool leftOn, rightOn, hazardsOn, blinkVisible = true;
    private float blinkTimer;

    public bool HeadlightsOn => headlightsOn;
    public bool HazardsOn => hazardsOn;

    private void Awake()
    {
        if (driveController == null) driveController = GetComponent<CarDriveController>();
        headlights = FindLights("Headlight_");
        rearLights = FindLights("TailLight_");
        leftIndicators = FindLights("Indicator_Left_");
        rightIndicators = FindLights("Indicator_Right_");
        ApplyHeadlights();
        ApplyIndicators(false);
    }

    private void Update()
    {
        if (Application.isEditor)
        {
            if (Input.GetKeyDown(KeyCode.L)) ToggleHeadlights();
            if (Input.GetKeyDown(KeyCode.Q)) ToggleLeftIndicator();
            if (Input.GetKeyDown(KeyCode.E)) ToggleRightIndicator();
            if (Input.GetKeyDown(KeyCode.H)) ToggleHazards();
        }

        bool braking = driveController != null && driveController.IsBraking;
        for (int i = 0; i < rearLights.Length; i++)
            if (rearLights[i] != null) rearLights[i].intensity = braking ? 12f : 3f;

        if (leftOn || rightOn || hazardsOn)
        {
            blinkTimer += Time.deltaTime;
            if (blinkTimer >= blinkInterval)
            {
                blinkTimer = 0f;
                blinkVisible = !blinkVisible;
                ApplyIndicators(blinkVisible);
            }
        }
        else ApplyIndicators(false);
    }

    public void ToggleHeadlights() => SetHeadlights(!headlightsOn);
    public void SetHeadlights(bool enabled) { headlightsOn = enabled; ApplyHeadlights(); }

    public void ToggleLeftIndicator()
    {
        leftOn = !leftOn; rightOn = false; hazardsOn = false; ResetBlink();
    }

    public void ToggleRightIndicator()
    {
        rightOn = !rightOn; leftOn = false; hazardsOn = false; ResetBlink();
    }

    public void ToggleHazards()
    {
        hazardsOn = !hazardsOn; leftOn = false; rightOn = false; ResetBlink();
    }

    public void CancelIndicators()
    {
        leftOn = false; rightOn = false; hazardsOn = false; ApplyIndicators(false);
    }

    private void ResetBlink()
    {
        blinkTimer = 0f; blinkVisible = true; ApplyIndicators(true);
    }

    private void ApplyHeadlights()
    {
        for (int i = 0; i < headlights.Length; i++)
            if (headlights[i] != null) headlights[i].enabled = headlightsOn;
    }

    private void ApplyIndicators(bool visible)
    {
        bool leftVisible = visible && (leftOn || hazardsOn);
        bool rightVisible = visible && (rightOn || hazardsOn);
        SetLights(leftIndicators, leftVisible);
        SetLights(rightIndicators, rightVisible);
    }

    private static void SetLights(Light[] lights, bool enabled)
    {
        for (int i = 0; i < lights.Length; i++)
            if (lights[i] != null) lights[i].enabled = enabled;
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