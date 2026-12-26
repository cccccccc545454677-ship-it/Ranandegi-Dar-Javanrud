using UnityEngine;
using UnityEngine.Events;

public class VehicleServicePoint : MonoBehaviour
{
    public int repairPrice = 250;
    public int fuelPrice = 100;
    public float fuelAmount = 25f;
    public UnityEvent onServiced;
    private bool playerNearby;
    private VehicleFuelTank nearbyFuelTank;
    private Rigidbody nearbyVehicle;

    private void OnTriggerEnter(Collider other)
    {
        nearbyVehicle = other.attachedRigidbody;
        nearbyFuelTank = other.GetComponentInParent<VehicleFuelTank>();
        playerNearby = nearbyVehicle != null;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.attachedRigidbody == nearbyVehicle) { playerNearby = false; nearbyVehicle = null; nearbyFuelTank = null; }
    }

    public bool Repair()
    {
        if (!playerNearby || nearbyVehicle == null) return false;
        if (!Spend(repairPrice)) return false;
        nearbyVehicle.velocity = Vector3.zero;
        nearbyVehicle.angularVelocity = Vector3.zero;
        onServiced?.Invoke();
        return true;
    }

    public bool Refuel()
    {
        if (!playerNearby || nearbyFuelTank == null || !Spend(fuelPrice)) return false;
        nearbyFuelTank.AddFuel(fuelAmount);
        onServiced?.Invoke();
        return true;
    }

    private bool Spend(int amount)
    {
        int money = PlayerPrefs.GetInt("GameMoney", 0);
        if (money < amount) return false;
        PlayerPrefs.SetInt("GameMoney", money - amount);
        PlayerPrefs.Save();
        return true;
    }
}

public class VehicleFuelTank : MonoBehaviour
{
    public float capacity = 100f;
    public float fuel = 100f;
    public void AddFuel(float amount) { fuel = Mathf.Clamp(fuel + amount, 0f, capacity); }
}