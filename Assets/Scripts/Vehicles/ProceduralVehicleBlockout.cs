using UnityEngine;

/// <summary>
/// Generates a simple blockout vehicle for prototyping when no licensed 3D model
/// is available. It is not a finished or realistic car model. Add proper meshes,
/// materials, WheelColliders and CarDriveController references in the Unity scene.
/// </summary>
public class ProceduralVehicleBlockout : MonoBehaviour
{
    public enum VehicleStyle { Sedan, Hatchback, Suv, Pickup }

    [Header("Vehicle shape")]
    public VehicleStyle style = VehicleStyle.Sedan;
    public string vehicleDisplayName = "Prototype Car";
    public Color bodyColor = new Color(0.15f, 0.25f, 0.65f);
    [Min(2f)] public float length = 4.2f;
    [Min(1.4f)] public float width = 1.8f;
    [Min(1f)] public float bodyHeight = 0.65f;
    [Min(0.5f)] public float wheelRadius = 0.34f;
    [Min(1.5f)] public float wheelBase = 2.6f;
    [Min(0.1f)] public float wheelThickness = 0.22f;

    [Header("Materials (optional)")]
    public Material bodyMaterial;
    public Material glassMaterial;
    public Material tireMaterial;
    public Material lightMaterial;

    [ContextMenu("Build Vehicle Blockout")]
    public void BuildVehicle()
    {
        Transform old = transform.Find("GeneratedVehicleBlockout");
        if (old != null) DestroyImmediate(old.gameObject);

        GameObject rootObject = new GameObject("GeneratedVehicleBlockout");
        Transform root = rootObject.transform;
        root.SetParent(transform, false);

        float cabinLength = style == VehicleStyle.Hatchback ? length * 0.48f : length * 0.42f;
        float cabinHeight = bodyHeight * (style == VehicleStyle.Suv ? 1.05f : 0.78f);
        float bodyY = wheelRadius + bodyHeight * 0.5f;

        CreateBox(root, "Lower_Body", new Vector3(0f, bodyY, 0f),
            new Vector3(width, bodyHeight, length), bodyMaterial, bodyColor);

        float cabinZ = style == VehicleStyle.Pickup ? -length * 0.12f : -length * 0.03f;
        CreateBox(root, "Cabin", new Vector3(0f, bodyY + bodyHeight * 0.55f, cabinZ),
            new Vector3(width * 0.82f, cabinHeight, cabinLength), glassMaterial, new Color(0.25f, 0.45f, 0.58f));

        if (style == VehicleStyle.Pickup)
        {
            CreateBox(root, "Pickup_Bed", new Vector3(0f, bodyY + bodyHeight * 0.58f, length * 0.31f),
                new Vector3(width * 0.86f, bodyHeight * 0.45f, length * 0.32f), bodyMaterial, bodyColor);
        }

        float axleZ = wheelBase * 0.5f;
        CreateWheel(root, "Front_Left_Wheel", new Vector3(-width * 0.5f, wheelRadius, -axleZ));
        CreateWheel(root, "Front_Right_Wheel", new Vector3(width * 0.5f, wheelRadius, -axleZ));
        CreateWheel(root, "Rear_Left_Wheel", new Vector3(-width * 0.5f, wheelRadius, axleZ));
        CreateWheel(root, "Rear_Right_Wheel", new Vector3(width * 0.5f, wheelRadius, axleZ));

        CreateBox(root, "Front_Bumper", new Vector3(0f, wheelRadius * 0.8f, -length * 0.49f),
            new Vector3(width * 0.92f, 0.18f, 0.16f), bodyMaterial, bodyColor);
        CreateBox(root, "Rear_Bumper", new Vector3(0f, wheelRadius * 0.8f, length * 0.49f),
            new Vector3(width * 0.92f, 0.18f, 0.16f), bodyMaterial, bodyColor);

        CreateBox(root, "Front_Lights", new Vector3(0f, bodyY + bodyHeight * 0.12f, -length * 0.502f),
            new Vector3(width * 0.62f, 0.12f, 0.035f), lightMaterial, Color.white);
        CreateBox(root, "Rear_Lights", new Vector3(0f, bodyY + bodyHeight * 0.12f, length * 0.502f),
            new Vector3(width * 0.62f, 0.12f, 0.035f), lightMaterial, Color.red);

        rootObject.name = vehicleDisplayName + "_Blockout";
        Debug.Log("Generated a placeholder " + style + " vehicle blockout. Add production 3D assets, colliders, WheelColliders and driving components in Unity.");
    }

    private void CreateWheel(Transform root, string objectName, Vector3 position)
    {
        GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wheel.name = objectName;
        wheel.transform.SetParent(root, false);
        wheel.transform.localPosition = position;
        wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        wheel.transform.localScale = new Vector3(wheelRadius * 2f, wheelThickness * 0.5f, wheelRadius * 2f);
        ApplyMaterial(wheel, tireMaterial, Color.black);
    }

    private void CreateBox(Transform root, string objectName, Vector3 position,
        Vector3 scale, Material material, Color fallbackColor)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = objectName;
        part.transform.SetParent(root, false);
        part.transform.localPosition = position;
        part.transform.localScale = scale;
        ApplyMaterial(part, material, fallbackColor);
    }

    private void ApplyMaterial(GameObject target, Material material, Color fallbackColor)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (material != null)
            renderer.sharedMaterial = material;
        else
            renderer.material.color = fallbackColor;
    }
}
