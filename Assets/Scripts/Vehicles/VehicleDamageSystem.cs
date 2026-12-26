using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Collision-based vehicle damage. Add this component to the same GameObject
/// as CarDriveController and a Rigidbody. Damage reduces engine power and top speed.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class VehicleDamageSystem : MonoBehaviour
{
    [Header("Durability")]
    [SerializeField, Min(1f)] private float maximumHealth = 100f;
    [SerializeField, Min(0f)] private float minimumImpactSpeedKph = 18f;
    [SerializeField, Min(0f)] private float damagePerImpactSpeed = 1.4f;

    [Header("Events")]
    public UnityEvent<float> onHealthChanged;
    public UnityEvent onVehicleDestroyed;

    private float currentHealth;
    private CarDriveController driving;

    public float CurrentHealth => currentHealth;
    public float MaximumHealth => maximumHealth;
    public float HealthPercent => maximumHealth <= 0f ? 0f : currentHealth / maximumHealth;
    public bool IsDestroyed => currentHealth <= 0f;

    private void Awake()
    {
        currentHealth = maximumHealth;
        driving = GetComponent<CarDriveController>();
        UpdateDrivingPerformance();
        onHealthChanged?.Invoke(currentHealth);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (IsDestroyed || collision == null) return;

        float impactSpeedKph = collision.relativeVelocity.magnitude * 3.6f;
        if (impactSpeedKph < minimumImpactSpeedKph) return;

        float damage = (impactSpeedKph - minimumImpactSpeedKph) * damagePerImpactSpeed;
        ApplyDamage(damage);
    }

    public void ApplyDamage(float amount)
    {
        if (amount <= 0f || IsDestroyed) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        UpdateDrivingPerformance();
        onHealthChanged?.Invoke(currentHealth);

        if (IsDestroyed)
        {
            if (driving != null) driving.SetThrottle(0f);
            onVehicleDestroyed?.Invoke();
        }
    }

    /// <summary>Restore the vehicle to full health at a repair point or from a UI button.</summary>
    public void RepairVehicle()
    {
        currentHealth = maximumHealth;
        UpdateDrivingPerformance();
        onHealthChanged?.Invoke(currentHealth);
    }

    private void UpdateDrivingPerformance()
    {
        if (driving == null) return;

        // A damaged vehicle becomes progressively slower; at zero health it cannot accelerate.
        float performance = Mathf.Lerp(0f, 1f, HealthPercent);
        driving.SetDamageMultiplier(performance);
    }
}
