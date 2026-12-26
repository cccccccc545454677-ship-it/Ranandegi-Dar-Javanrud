using UnityEngine;
using UnityEngine.Events;

public class ParkingZone : MonoBehaviour
{
    public float maxSpeedForParking = 0.5f;
    public UnityEvent onVehicleParked;
    private Rigidbody candidate;
    private bool reported;

    private void OnTriggerEnter(Collider other)
    {
        candidate = other.attachedRigidbody;
        reported = false;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.attachedRigidbody == candidate) { candidate = null; reported = false; }
    }
    private void FixedUpdate()
    {
        if (candidate == null || reported) return;
        if (candidate.velocity.magnitude <= maxSpeedForParking)
        {
            reported = true;
            onVehicleParked?.Invoke();
        }
    }
}