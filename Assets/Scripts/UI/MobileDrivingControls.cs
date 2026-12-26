using UnityEngine;

/// <summary>
/// Hold controls for Android landscape driving.
/// Attach to the same vehicle object as CarDriveController.
/// </summary>
public class MobileDrivingControls : MonoBehaviour
{
    [SerializeField] private CarDriveController car;
    [SerializeField] private float buttonWidth = 112f;
    [SerializeField] private float buttonHeight = 82f;
    [SerializeField, Range(0.1f, 1f)] private float reversePower = 0.55f;

    private GUIStyle buttonStyle;\n    private VehicleAudioController vehicleAudio;\n    private bool hornWasPressed;

    private void Awake()
    {
        if (car == null) car = GetComponent<CarDriveController>();\n        vehicleAudio = GetComponent<VehicleAudioController>();
    }

    private void OnDisable()
    {
        if (car == null) return;
        car.SetThrottle(0f);
        car.SetSteering(0f);
        car.SetBrake(false);
    }

    private void OnGUI()
    {
        if (car == null) return;

        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = Mathf.Clamp(Screen.width / 38, 18, 32),
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            buttonStyle.normal.textColor = Color.white;
            buttonStyle.hover.textColor = Color.white;
            buttonStyle.active.textColor = Color.yellow;
        }

        float margin = 24f;
        float bottom = Screen.height - buttonHeight - margin;

        bool left = GUI.RepeatButton(
            new Rect(margin, bottom, buttonWidth, buttonHeight), "◀", buttonStyle);
        bool right = GUI.RepeatButton(
            new Rect(margin + buttonWidth + 12f, bottom, buttonWidth, buttonHeight), "▶", buttonStyle);

        float rightGroupX = Screen.width - margin - buttonWidth * 2f - 12f;
        bool brake = GUI.RepeatButton(
            new Rect(rightGroupX, bottom, buttonWidth, buttonHeight), "ترمز", buttonStyle);
        bool gas = GUI.RepeatButton(
            new Rect(Screen.width - margin - buttonWidth, bottom, buttonWidth, buttonHeight), "گاز", buttonStyle);
        bool reverse = GUI.RepeatButton(
            new Rect(rightGroupX, bottom - buttonHeight - 12f, buttonWidth, buttonHeight), "عقب", buttonStyle);

        float steering = left == right ? 0f : (left ? -1f : 1f);
        float throttle = gas == reverse ? 0f : (gas ? 1f : -reversePower);

        car.SetSteering(steering);
        car.SetThrottle(throttle);
        car.SetBrake(brake);
    }
}
