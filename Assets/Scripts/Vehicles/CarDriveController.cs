using UnityEngine;

/// <summary>
/// Basic mobile-friendly car controller for Ranandegi Dar Javanrud.
/// Uses WheelColliders. No clutch control; gears are automatic.
/// </summary>
public class CarDriveController : MonoBehaviour
{
    [Header("Wheel colliders")]
    [SerializeField] private WheelCollider frontLeft;
    [SerializeField] private WheelCollider frontRight;
    [SerializeField] private WheelCollider rearLeft;
    [SerializeField] private WheelCollider rearRight;

    [Header("Wheel visuals")]
    [SerializeField] private Transform frontLeftVisual;
    [SerializeField] private Transform frontRightVisual;
    [SerializeField] private Transform rearLeftVisual;
    [SerializeField] private Transform rearRightVisual;

    [Header("Driving")]
    [SerializeField] private float motorTorque = 1500f;
    [SerializeField] private float brakeTorque = 3000f;
    [SerializeField] private float maxSteerAngle = 30f;
    [SerializeField] private float maxSpeedKph = 180f;
    [SerializeField] private Rigidbody carBody;

    // UI buttons/sliders call these methods on mobile.
    private float throttleInput;
    private float steeringInput;
    private bool braking;
    private float damageMultiplier = 1f;

    /// <summary>Called by VehicleDamageSystem. 1 = full power, lower values = damaged car.</summary>
    public void SetDamageMultiplier(float value)
    {
        damageMultiplier = Mathf.Clamp(value, 0.15f, 1f);
    }

    public float SpeedKph { get; private set; }

    private void Awake()
    {
        if (carBody == null) carBody = GetComponent<Rigidbody>();
        if (carBody != null) carBody.centerOfMass += Vector3.down * 0.4f;
    }

    public void SetThrottle(float value)
    {
        throttleInput = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetSteering(float value)
    {
        steeringInput = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetBrake(bool value)
    {
        braking = value;
    }

    // Optional keyboard testing in the Unity Editor.
    private void Update()
    {
        if (Application.isEditor)
        {
            SetThrottle(Input.GetAxis("Vertical"));
            SetSteering(Input.GetAxis("Horizontal"));
            if (Input.GetKeyDown(KeyCode.Space)) SetBrake(true);
            if (Input.GetKeyUp(KeyCode.Space)) SetBrake(false);
        }

        UpdateWheelVisual(frontLeft, frontLeftVisual);
        UpdateWheelVisual(frontRight, frontRightVisual);
        UpdateWheelVisual(rearLeft, rearLeftVisual);
        UpdateWheelVisual(rearRight, rearRightVisual);
    }

    private void FixedUpdate()
    {
        if (carBody == null) return;

        SpeedKph = carBody.velocity.magnitude * 3.6f;

        float steer = steeringInput * maxSteerAngle;
        if (frontLeft != null) frontLeft.steerAngle = steer;
        if (frontRight != null) frontRight.steerAngle = steer;

        float torque = SpeedKph < maxSpeedKph * damageMultiplier ? throttleInput * motorTorque * damageMultiplier : 0f;
        if (rearLeft != null) rearLeft.motorTorque = torque;
        if (rearRight != null) rearRight.motorTorque = torque;

        float brake = braking ? brakeTorque : 0f;
        ApplyBrake(frontLeft, brake);
        ApplyBrake(frontRight, brake);
        ApplyBrake(rearLeft, brake);
        ApplyBrake(rearRight, brake);
    }

    private void ApplyBrake(WheelCollider wheel, float value)
    {
        if (wheel != null) wheel.brakeTorque = value;
    }

    private void UpdateWheelVisual(WheelCollider wheel, Transform visual)
    {
        if (wheel == null || visual == null) return;

        wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
        visual.SetPositionAndRotation(position, rotation);
    }
}
