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
    [SerializeField] private float maxSpeedKph = 180f;\n    [SerializeField, Range(0f, 0.8f)] private float highSpeedSteerReduction = 0.45f;
    [SerializeField] private Rigidbody carBody;

    private float throttleInput;
    private float steeringInput;
    private bool braking;
    private float damageMultiplier = 1f;

    /// <summary>0 = destroyed/no engine power; 1 = full engine power.</summary>
    public void SetDamageMultiplier(float value)
    {
        damageMultiplier = Mathf.Clamp01(value);
        if (damageMultiplier <= 0f)
            throttleInput = 0f;
    }

    public float SpeedKph { get; private set; }
    public float DamageMultiplier => damageMultiplier;
    public bool IsBraking => braking;

    private void Awake()
    {
        if (carBody == null) carBody = GetComponent<Rigidbody>();
        if (carBody != null) carBody.centerOfMass += Vector3.down * 0.4f;
    }

    public void SetThrottle(float value)
    {
        throttleInput = damageMultiplier <= 0f ? 0f : Mathf.Clamp(value, -1f, 1f);
    }

    public void SetSteering(float value) => steeringInput = Mathf.Clamp(value, -1f, 1f);
    public void SetBrake(bool value) => braking = value;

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
        float speedFactor = Mathf.Clamp01(SpeedKph / Mathf.Max(1f, maxSpeedKph));\n        float steerAuthority = 1f - highSpeedSteerReduction * speedFactor;\n        float steer = steeringInput * maxSteerAngle * steerAuthority;
        if (frontLeft != null) frontLeft.steerAngle = steer;
        if (frontRight != null) frontRight.steerAngle = steer;

        float torque = damageMultiplier > 0f && SpeedKph < maxSpeedKph * damageMultiplier
            ? throttleInput * motorTorque * damageMultiplier : 0f;

        if (rearLeft != null) rearLeft.motorTorque = torque;
        if (rearRight != null) rearRight.motorTorque = torque;

        float brake = braking ? brakeTorque : 0f;
        ApplyBrake(frontLeft, brake);
        ApplyBrake(frontRight, brake);
        ApplyBrake(rearLeft, brake);
        ApplyBrake(rearRight, brake);
    }

    private static void ApplyBrake(WheelCollider wheel, float value)
    {
        if (wheel != null) wheel.brakeTorque = value;
    }

    private static void UpdateWheelVisual(WheelCollider wheel, Transform visual)
    {
        if (wheel == null || visual == null) return;
        wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
        visual.SetPositionAndRotation(position, rotation);
    }
}
