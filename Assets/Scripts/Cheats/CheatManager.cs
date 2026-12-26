using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Project-specific GTA-inspired cheat system for Ranandegi Dar Javanrud.
/// Attach to the vehicle. Assign its Rigidbody and connect UnityEvents in Inspector.
/// </summary>
public class CheatManager : MonoBehaviour
{
    [Header("Vehicle")]
    [SerializeField] private Rigidbody vehicleBody;
    [SerializeField] private Transform vehicleTransform;
    [SerializeField] private float nitroImpulse = 22f;
    [SerializeField] private float jumpImpulse = 8f;
    [SerializeField] private float jetpackForce = 12f;
    [SerializeField] private float turboMultiplier = 1.8f;

    [Header("Game events - connect these to actual game systems")]
    public UnityEvent onHealthAndArmor;
    public UnityEvent onAmmoRefill;
    public UnityEvent onClearWantedLevel;
    public UnityEvent onWantedLevelIncrease;
    public UnityEvent onSpawnSportsCar;
    public UnityEvent onSpawnOffroadCar;
    public UnityEvent onSpawnMotorcycle;
    public UnityEvent onUnlockAllCars;
    public UnityEvent onToggleNight;
    public UnityEvent onToggleRain;
    public UnityEvent onToggleFog;
    public UnityEvent onRepairVisualDamage;
    public UnityEvent<int> onMoneyChanged;
    public UnityEvent<string> onMessage;
    [Tooltip("Connect this event to vehicle, player and world systems for GTA V-style cheats.")]
    public UnityEvent<string> onGtaVCheat;

    [Header("Save")]
    [SerializeField] private int startingMoney = int.MaxValue;

    private string typedCode = "";
    private bool panelOpen;
    private bool flyingCar;
    private bool jetpackOn;
    private bool betterHandling;
    private bool turboOn;
    private bool invincible;
    private bool slowMotion;
    private float normalTimeScale = 1f;
    private float baseDrag;
    private float baseAngularDrag;
    private float baseMass;
    private bool baseGravity;
    private int money;

    private void Awake()
    {
        if (vehicleBody == null) vehicleBody = GetComponent<Rigidbody>();
        if (vehicleTransform == null) vehicleTransform = transform;
        money = int.MaxValue;
        PlayerPrefs.SetInt("GameMoney", int.MaxValue);
        PlayerPrefs.Save();
        if (vehicleBody != null)
        {
            baseDrag = vehicleBody.drag;
            baseAngularDrag = vehicleBody.angularDrag;
            baseMass = vehicleBody.mass;
            baseGravity = vehicleBody.useGravity;
        }
    }

    private void Update()
    {
        // F7 is for editor/keyboard testing. Mobile UI must call TogglePanel().
        if (Input.GetKeyDown(KeyCode.F7)) TogglePanel();
        if (jetpackOn && vehicleBody != null)
            vehicleBody.AddForce(Vector3.up * jetpackForce, ForceMode.Acceleration);
    }

    public void TogglePanel() { panelOpen = !panelOpen; }

    private void OnGUI()
    {
        if (!panelOpen) return;
        GUI.Box(new Rect(15, 15, 320, 145), "CHEAT CODES");
        GUI.Label(new Rect(25, 43, 290, 22), "Enter code:");
        typedCode = GUI.TextField(new Rect(25, 67, 200, 28), typedCode, 32);
        if (GUI.Button(new Rect(235, 67, 85, 28), "Apply")) SubmitCode();
        GUI.Label(new Rect(25, 101, 290, 42), "Examples: HESOYAM, ROCKETMAN, NITRO, FLYCAR");
    }

    public void SetTypedCode(string value) { typedCode = value; }
    public void SubmitCode()
    {
        string code = typedCode.Trim().ToUpperInvariant();
        typedCode = "";
        bool success = ApplyCode(code);
        onMessage?.Invoke(success ? "Code activated: " + code : "Unknown code");
    }

    public bool ApplyCode(string rawCode)
    {
        string code = rawCode.Trim().ToUpperInvariant();
        switch (code)
        {
            // Health, weapons and wanted level: events connect to the relevant game systems.
            case "HESOYAM": case "BAGUVIX": onHealthAndArmor?.Invoke(); return true;
            case "FULLCLIP": case "WANRLTW": onAmmoRefill?.Invoke(); return true;
            case "AEZAKMI": case "ASNAEB": onClearWantedLevel?.Invoke(); return true;
            case "TURNUPTHEHEAT": onWantedLevelIncrease?.Invoke(); return true;

            // Movement and vehicle cheats.
            case "ROCKETMAN": jetpackOn = !jetpackOn; return true;
            case "NITRO": PushForward(nitroImpulse); return true;
            case "SUPERJUMP": PushUp(jumpImpulse); return true;
            case "FLYCAR": flyingCar = !flyingCar; SetGravity(!flyingCar); return true;
            case "STICKLIKEGLUE": betterHandling = !betterHandling; ApplyHandling(); return true;
            case "TURBO": turboOn = !turboOn; ApplyTurboMass(); return true;
            case "REPAIR": RepairVehicle(); return true;
            case "INVINCIBLE": invincible = !invincible; onMessage?.Invoke("Invincibility toggle: " + invincible); return true;

            // GTA V PC cheat names. Systems not yet present are forwarded by onGtaVCheat.
            case "VINEWOOD": case "BANDIT": case "BUZZOFF": case "BARNSTORM":
            case "FLYSPRAY": case "TRASHED":
                onGtaVCheat?.Invoke(code); return true;
            case "PAINKILLER":
                invincible = !invincible;
                onGtaVCheat?.Invoke(code);
                onMessage?.Invoke("Invincibility toggle: " + invincible);
                return true;
            case "TURTLE": onHealthAndArmor?.Invoke(); onGtaVCheat?.Invoke(code); return true;
            case "TOOLUP": onAmmoRefill?.Invoke(); onGtaVCheat?.Invoke(code); return true;
            case "HOPTOIT": PushUp(jumpImpulse * 1.5f); return true;
            case "CATCHME": case "GOTGILLS": case "SKYDIVE": case "FLOATER":
            case "LIQUOR": case "SKYFALL":
                onGtaVCheat?.Invoke(code); return true;
            case "MAKEITRAIN": case "SNOWDAY":
                onGtaVCheat?.Invoke(code); return true;
            case "SLOWMO": case "DEADEYE":
                slowMotion = !slowMotion;
                Time.timeScale = slowMotion ? 0.5f : normalTimeScale;
                Time.fixedDeltaTime = 0.02f * Time.timeScale;
                onGtaVCheat?.Invoke(code);
                return true;

            // Money and vehicle selection.
            case "MONEY": case "BAGOWPG": AddMoney(100000); return true;
            case "RICH": AddMoney(1000000); return true;
            case "SPORTCAR": case "COMET": case "RAPIDGT": onSpawnSportsCar?.Invoke(); return true;
            case "OFFROAD": onSpawnOffroadCar?.Invoke(); return true;
            case "BIKE": case "ROCKET": onSpawnMotorcycle?.Invoke(); return true;
            case "ALLCARS": onUnlockAllCars?.Invoke(); return true;

            // World effects.
            case "NIGHT": onToggleNight?.Invoke(); return true;
            case "RAIN": onToggleRain?.Invoke(); return true;
            case "FOG": onToggleFog?.Invoke(); return true;

            default: return false;
        }
    }

    private void PushForward(float force)
    {
        if (vehicleBody != null)
            vehicleBody.AddForce(vehicleTransform.forward * force, ForceMode.VelocityChange);
    }

    private void PushUp(float force)
    {
        if (vehicleBody != null)
            vehicleBody.AddForce(Vector3.up * force, ForceMode.VelocityChange);
    }

    private void SetGravity(bool enabled)
    {
        if (vehicleBody != null) vehicleBody.useGravity = enabled ? baseGravity : false;
    }

    private void ApplyHandling()
    {
        if (vehicleBody == null) return;
        vehicleBody.drag = betterHandling ? baseDrag + 0.8f : baseDrag;
        vehicleBody.angularDrag = betterHandling ? baseAngularDrag + 1.5f : baseAngularDrag;
    }

    private void ApplyTurboMass()
    {
        if (vehicleBody != null)
            vehicleBody.mass = turboOn ? baseMass / turboMultiplier : baseMass;
    }

    private void RepairVehicle()
    {
        if (vehicleBody != null)
        {
            vehicleBody.velocity = Vector3.zero;
            vehicleBody.angularVelocity = Vector3.zero;
        }
        onRepairVisualDamage?.Invoke();
    }

    private void AddMoney(int amount)
    {
        money = int.MaxValue;
        PlayerPrefs.SetInt("GameMoney", money);
        PlayerPrefs.Save();
        onMoneyChanged?.Invoke(money);
    }
}
