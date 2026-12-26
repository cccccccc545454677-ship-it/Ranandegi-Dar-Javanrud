using UnityEngine;

/// <summary>Switches between the chase camera and a basic cabin camera.</summary>
public class VehicleInteriorController : MonoBehaviour
{
    [SerializeField] private Camera interiorCamera;
    [SerializeField] private Light cabinLight;
    [SerializeField] private JavanrudFollowCamera exteriorFollowCamera;
    [SerializeField] private bool interiorView;
    private GUIStyle buttonStyle;

    private void Awake()
    {
        if (exteriorFollowCamera == null) exteriorFollowCamera = FindObjectOfType<JavanrudFollowCamera>();
        if (interiorCamera == null)
        {
            Transform point = transform.Find("InteriorCameraPoint");
            if (point != null)
            {
                GameObject cameraObject = new GameObject("InteriorCamera");
                cameraObject.transform.SetParent(point, false);
                interiorCamera = cameraObject.AddComponent<Camera>();
                cameraObject.tag = "Untagged";
                interiorCamera.fieldOfView = 72f;
            }
        }
        if (cabinLight == null)
        {
            Transform lightPoint = transform.Find("CabinInteriorLight");
            if (lightPoint != null) cabinLight = lightPoint.GetComponent<Light>();
        }
        if (interiorCamera != null) interiorCamera.enabled = false;
        if (cabinLight != null) cabinLight.enabled = false;
    }

    public void ToggleInteriorView()
    {
        interiorView = !interiorView;
        if (interiorCamera != null) interiorCamera.enabled = interiorView;
        if (exteriorFollowCamera != null) exteriorFollowCamera.enabled = !interiorView;
    }

    public void ToggleCabinLight()
    {
        if (cabinLight != null) cabinLight.enabled = !cabinLight.enabled;
    }

    private void OnGUI()
    {
        if (buttonStyle == null)
        {
            buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize = Mathf.Clamp(Screen.width / 55, 16, 25);
        }
        if (GUI.Button(new Rect(Screen.width - 190f, 18f, 170f, 52f),
            interiorView ? "نمای بیرونی" : "داخل کابین", buttonStyle))
            ToggleInteriorView();
    }
}
