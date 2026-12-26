using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class GarageVehicle
{
    public string displayName;
    public GameObject vehiclePrefab;
    public int price;
}

public class VehicleGarageManager : MonoBehaviour
{
    public GarageVehicle[] vehicles;
    public Transform spawnPoint;
    public UnityEvent<string> onVehicleSelected;
    private GameObject currentVehicle;
    private int selectedIndex;

    public int VehicleCount => vehicles == null ? 0 : vehicles.Length;

    public void SelectVehicle(int index)
    {
        if (vehicles == null || index < 0 || index >= vehicles.Length) return;
        selectedIndex = index;
        onVehicleSelected?.Invoke(vehicles[index].displayName);
    }

    public void SpawnSelectedVehicle()
    {
        if (vehicles == null || vehicles.Length == 0) return;
        GarageVehicle item = vehicles[Mathf.Clamp(selectedIndex, 0, vehicles.Length - 1)];
        if (item.vehiclePrefab == null || spawnPoint == null) return;
        if (currentVehicle != null) Destroy(currentVehicle);
        currentVehicle = Instantiate(item.vehiclePrefab, spawnPoint.position, spawnPoint.rotation);
    }

    public string GetVehicleName(int index)
    {
        if (vehicles == null || index < 0 || index >= vehicles.Length) return "";
        return vehicles[index].displayName;
    }
}