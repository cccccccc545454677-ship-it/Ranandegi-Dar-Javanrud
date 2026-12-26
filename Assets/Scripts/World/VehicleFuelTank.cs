using UnityEngine;

/// <summary>Simple vehicle fuel storage used by mapped free fuel stations.</summary>
public class VehicleFuelTank : MonoBehaviour
{
    [Min(1f)] public float capacity = 100f;
    [SerializeField, Min(0f)] private float fuel = 100f;
    public float Fuel => fuel;
    public float FuelPercent => capacity <= 0f ? 0f : fuel / capacity;

    public void AddFuel(float amount)
    {
        fuel = Mathf.Clamp(fuel + amount, 0f, capacity);
    }

    public bool ConsumeFuel(float amount)
    {
        if (amount <= 0f || fuel < amount) return false;
        fuel -= amount;
        return true;
    }
}
