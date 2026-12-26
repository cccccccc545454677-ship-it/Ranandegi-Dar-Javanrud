using UnityEngine;

/// <summary>
/// Simple on-screen hold controls for Android landscape driving.
/// Attach this component to the active vehicle.
/// </summary>
public class MobileDrivingControls : MonoBehaviour
{
    [SerializeField] private CarDriveController car;
    [SerializeField] private float buttonWidth = 112f;
    [SerializeField] private float buttonHeight = 82f;

    private GUIStyle buttonStyle;

    private void Awake()
    {
        if (car == null) car = GetComponent<CarDriveController>();
    }

    private void OnGUI()
    {
        if (car == null) return;

        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = Mathf.Clamp(Screen.width / 38, 18, 32);
            buttonStyle.fontStyle = FontStyle.Bold;
            buttonStyle.normal.textColor = Color.white;
            buttonStyle.hover.textColor = Color.white;
            buttonStyle.active.textColor = Color.yellow;
        }

        float margin = 24f;
        float bottom = Screen.height - buttonHeight - margin;

        bool left = GUI.RepeatButton(new Rect(margin, bottom, buttonWidth, buttonHeight), "◀", buttonStyle);
        bool right = GUI.RepeatButton(new Rect(margin + buttonWidth + 12f, bottom, buttonWidth, buttonHeight), "▶", buttonStyle);
        bool brake = GUI.RepeatButton(new Rect(Screen.width - margin - buttonWidth * 2f - 12f, bottom, buttonWidth, buttonHeight), "ترمز", buttonStyle);
        bool gas = GUI.RepeatButton(new Rect(Screen.width - margin - buttonWidth, bottom, buttonWidth, buttonHeight), "گاز", buttonStyle);

        float steering = left == right ? 0f : (left ? -1f : 1f);
        car.SetSteering(steering);
        car.SetThrottle(gas ? 1f : 0f);
        car.SetBrake(brake);
    }
}
