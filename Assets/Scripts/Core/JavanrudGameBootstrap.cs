using System.Collections;
using UnityEngine;

/// <summary>
/// Connects the runtime menu, garage, spawned vehicle and driving audio.
/// Add this component to an active GameObject in the gameplay scene.
/// Assign a configured VehicleGarageManager and DrivingAudioManager in Inspector.
/// Vehicle prefabs must contain CarDriveController and Rigidbody components.
/// </summary>
public class JavanrudGameBootstrap : MonoBehaviour
{
    [Header("Scene systems")]
    [SerializeField] private JavanrudMainMenu mainMenu;
    [SerializeField] private VehicleGarageManager garage;
    [SerializeField] private DrivingAudioManager audioManager;

    private void Awake()
    {
        if (garage == null) garage = FindObjectOfType<VehicleGarageManager>();
        if (audioManager == null) audioManager = FindObjectOfType<DrivingAudioManager>();
    }

    private IEnumerator Start()
    {
        // The menu creates its Canvas during Start, so wait until it exists.
        while (mainMenu == null)
        {
            mainMenu = FindObjectOfType<JavanrudMainMenu>();
            if (mainMenu == null) yield return null;
        }

        mainMenu.onStartFreeDrive.AddListener(StartFreeDrive);
        mainMenu.onOpenGarage.AddListener(OpenGarage);
    }

    public void StartFreeDrive()
    {
        SpawnSelectedVehicle();
    }

    public void OpenGarage()
    {
        // Basic first-vehicle action until a dedicated vehicle-selection screen is added.
        SpawnSelectedVehicle();
    }

    public void SpawnSelectedVehicle()
    {
        if (garage == null)
        {
            Debug.LogWarning("JavanrudGameBootstrap: VehicleGarageManager is not assigned.");
            return;
        }

        if (garage.VehicleCount <= 0)
        {
            Debug.LogWarning("JavanrudGameBootstrap: Add at least one vehicle prefab to the garage.");
            return;
        }

        garage.SelectVehicle(0);
        garage.SpawnSelectedVehicle();

        // Give the audio manager the spawned car's Rigidbody.
        CarDriveController car = FindObjectOfType<CarDriveController>();
        if (car != null)
        {
            Rigidbody body = car.GetComponent<Rigidbody>();
            if (audioManager != null) audioManager.vehicleBody = body;

            JavanrudFollowCamera followCamera = FindObjectOfType<JavanrudFollowCamera>();
            if (followCamera != null) followCamera.target = car.transform;

            VehicleHud hud = FindObjectOfType<VehicleHud>();
            if (hud != null) hud.SetVehicle(car.gameObject);
        }
    }
}
