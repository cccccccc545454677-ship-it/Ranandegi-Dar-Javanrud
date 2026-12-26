using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// GTA-style cheat console for "Ranandegi Dar Javanrud".
/// Attach to the player/car GameObject. Assign the vehicle Rigidbody in the Inspector.
/// These are project-specific commands; they are not the complete cheat list from GTA.
/// </summary>
public class CheatManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody vehicleBody;
    [SerializeField] private Transform vehicleTransform;

    [Header("Game values")]
    [SerializeField] private float nitroImpulse = 22f;
    [SerializeField] private float jumpImpulse = 8f;
    [SerializeField] private float jetpackForce = 12f;
    [SerializeField] private int startingMoney = 0;

    [Header("Optional UI events")]
    public UnityEvent onHealthCheat;
    public UnityEvent onAmmoCheat;
    public UnityEvent onWantedLevelCleared;
    public UnityEvent<int> onMoneyChanged;

    private string input = "";
    private bool cheatPanelOpen;
    private bool flyingCar;
    private bool jetpackOn;
    private bool betterHandling;
    private float originalDrag;
    private float originalAngularDrag;
    private bool originalUseGravity;

    private int money;

    private void Awake()
    {
        if (vehicleBody == null) vehicleBody = GetComponent<Rigidbody>();
        if (vehicleTransform == null) vehicleTransform = transform;

        money = PlayerPrefs.GetInt("GameMoney", startingMoney);

        if (vehicleBody != null)
        {
            originalDrag = vehicleBody.drag;
            originalAngularDrag = vehicleBody.angularDrag;
            originalUseGravity = vehicleBody.useGravity;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F7))
            cheatPanelOpen = !cheatPanelOpen;

        if (jetpackOn && vehicleBody != null)
            vehicleBody.AddForce(Vector3.up * jetpackForce, ForceMode.Acceleration);
    }

    private void OnGUI()
    {
        if (!cheatPanelOpen) return;

        GUI.Box(new Rect(15, 15, 300, 112), "GTA-style CHEATS  (F7)");
        GUI.Label(new Rect(25, 43, 270, 22), "Enter a code and press Enter:");
        GUI.SetNextControlName("CheatInput");
        input = GUI.TextField(new Rect(25, 67, 190, 25), input, 32);

        if (GUI.Button(new Rect(220, 67, 80, 25), "Apply"))
            SubmitCode();

        GUI.Label(new Rect(25, 94, 270, 20), "Codes: NITRO, REPAIR, FLYCAR, MONEY...");
    }

    public void SubmitCode()
    {
        string code = input.Trim().ToUpperInvariant();
        input = "";
        ApplyCode(code);
    }

    public bool ApplyCode(string code)
    {
        switch (code.Trim().ToUpperInvariant())
        {
            case "HESOYAM":
                onHealthCheat?.Invoke();
                return true;

            case "FULLCLIP":
                onAmmoCheat?.Invoke();
                return true;

            case "ROCKETMAN":
                jetpackOn = !jetpackOn;
                return true;

            case "STICKLIKEGLUE":
                ToggleBetterHandling();
                return true;

            case "AEZAKMI":
                onWantedLevelCleared?.Invoke();
                return true;

            case "NITRO":
                if (vehicleBody != null)
                {
                    Vector3 direction = vehicleTransform.forward;
                    vehicleBody.AddForce(direction * nitroImpulse, ForceMode.VelocityChange);
                }
                return true;

            case "REPAIR":
                RepairVehicle();
                return true;

            case "FLYCAR":
                ToggleFlyingCar();
                return true;

            case "MONEY":
                AddMoney(100000);
                return true;

            case "SUPERJUMP":
                if (vehicleBody != null)
                    vehicleBody.AddForce(Vector3.up * jumpImpulse, ForceMode.VelocityChange);
                return true;

            default:
                return false;
        }
    }

    private void RepairVehicle()
    {
        if (vehicleBody != null)
        {
            vehicleBody.velocity = Vector3.zero;
            vehicleBody.angularVelocity = Vector3.zero;
        }
        // Connect vehicle health/damage components here if the project adds them.
    }

    private void ToggleFlyingCar()
    {
        if (vehicleBody == null) return;

        flyingCar = !flyingCar;
        vehicleBody.useGravity = flyingCar ? false : originalUseGravity;
    }

    private void ToggleBetterHandling()
    {
        if (vehicleBody == null) return;

        betterHandling = !betterHandling;
        vehicleBody.drag = betterHandling ? originalDrag + 0.8f : originalDrag;
        vehicleBody.angularDrag = betterHandling ? originalAngularDrag + 1.5f : originalAngularDrag;
    }

    private void AddMoney(int amount)
    {
        money += amount;
        PlayerPrefs.SetInt("GameMoney", money);
        PlayerPrefs.Save();
        onMoneyChanged?.Invoke(money);
    }
}
