using UnityEngine;
using UnityEngine.Events;

public class VehicleServicePoint : MonoBehaviour
{
    [Header("Free service for this project")]
    public int repairPrice = 0;
    public int fuelPrice = 0;
    public float fuelAmount = 25f;
    public UnityEvent onServiced;

    private bool playerNearby;
    private VehicleFuelTank nearbyFuelTank;
    private VehicleDamageSystem nearbyDamage;
    private Rigidbody nearbyVehicle;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body == null) return;
        nearbyVehicle = body;
        nearbyFuelTank = body.GetComponent<VehicleFuelTank>();
        nearbyDamage = body.GetComponent<VehicleDamageSystem>();
        playerNearby = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.attachedRigidbody == nearbyVehicle)
        {
            playerNearby = false;
            nearbyVehicle = null;
            nearbyFuelTank = null;
            nearbyDamage = null;
        }
    }

    public bool Repair()
    {
        if (!playerNearby || nearbyVehicle == null) return false;
        nearbyVehicle.velocity = Vector3.zero;
        nearbyVehicle.angularVelocity = Vector3.zero;
        if (nearbyDamage != null) nearbyDamage.RepairVehicle();
        onServiced?.Invoke();
        return true;
    }

    public bool Refuel()
    {
        if (!playerNearby || nearbyFuelTank == null) return false;
        nearbyFuelTank.AddFuel(fuelAmount);
        onServiced?.Invoke();
        return true;
    }

    private void OnGUI()
    {
        if (!playerNearby) return;
        float width = 190f;
        float height = 58f;
        float x = Screen.width - width - 24f;
        float y = Screen.height * .5f - height;
        if (nearbyDamage != null && GUI.Button(new Rect(x, y, width, height), "تعمیر خودرو"))
            Repair();
        if (nearbyFuelTank != null && GUI.Button(new Rect(x, y + height + 10f, width, height), "سوخت‌گیری رایگان"))
            Refuel();
    }
}

public class VehicleFuelTank : MonoBehaviour
{
    public float capacity = 100f;
    public float fuel = 100f;
    public float FuelPercent => capacity <= 0f ? 0f : fuel / capacity;
    public void AddFuel(float amount) { fuel = Mathf.Clamp(fuel + amount, 0f, capacity); }
}
