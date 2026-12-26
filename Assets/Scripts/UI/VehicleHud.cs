using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Runtime mobile HUD showing vehicle speed and durability.
/// Add to an active scene object and assign the spawned car components,
/// or let it auto-find them after the vehicle spawns.
/// </summary>
public class VehicleHud : MonoBehaviour
{
    [Header("Vehicle references (optional)")]
    [SerializeField] private CarDriveController car;
    [SerializeField] private VehicleDamageSystem damage;

    [Header("HUD")]
    [SerializeField] private bool createHudAtRuntime = true;
    [SerializeField] private Vector2 speedPosition = new Vector2(-150f, 100f);
    [SerializeField] private Vector2 healthPosition = new Vector2(150f, 100f);

    private Text speedText;
    private Text healthText;
    private Slider healthBar;
    private Canvas hudCanvas;

    private void Start()
    {
        if (createHudAtRuntime) BuildHud();
        FindVehicle();
    }

    private void Update()
    {
        if (car == null || damage == null) FindVehicle();

        if (speedText != null)
            speedText.text = car != null ? Mathf.RoundToInt(car.SpeedKph) + " km/h" : "-- km/h";

        if (healthText != null)
            healthText.text = damage != null
                ? "سلامت ماشین: " + Mathf.CeilToInt(damage.CurrentHealth) + "/" + Mathf.CeilToInt(damage.MaximumHealth)
                : "سلامت ماشین: --";

        if (healthBar != null && damage != null)
        {
            healthBar.maxValue = Mathf.Max(1f, damage.MaximumHealth);
            healthBar.value = damage.CurrentHealth;
        }
    }

    public void SetVehicle(GameObject vehicle)
    {
        if (vehicle == null) return;
        car = vehicle.GetComponent<CarDriveController>();
        damage = vehicle.GetComponent<VehicleDamageSystem>();
    }

    private void FindVehicle()
    {
        if (car == null) car = FindObjectOfType<CarDriveController>();
        if (damage == null) damage = FindObjectOfType<VehicleDamageSystem>();
    }

    private void BuildHud()
    {
        GameObject canvasObject = new GameObject("VehicleHUDCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        hudCanvas = canvasObject.GetComponent<Canvas>();
        hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        speedText = CreateText(canvasObject.transform, "SpeedText", speedPosition,
            new Vector2(300, 90), 42, TextAnchor.MiddleCenter);
        healthText = CreateText(canvasObject.transform, "HealthText", healthPosition,
            new Vector2(420, 70), 30, TextAnchor.MiddleCenter);

        GameObject barObject = new GameObject("VehicleHealthBar", typeof(RectTransform), typeof(Slider));
        barObject.transform.SetParent(canvasObject.transform, false);
        RectTransform barRect = barObject.GetComponent<RectTransform>();
        barRect.anchorMin = new Vector2(1f, 0f);
        barRect.anchorMax = new Vector2(1f, 0f);
        barRect.pivot = new Vector2(1f, 0f);
        barRect.anchoredPosition = new Vector2(-45f, 45f);
        barRect.sizeDelta = new Vector2(360f, 28f);

        healthBar = barObject.GetComponent<Slider>();
        healthBar.minValue = 0f;
        healthBar.maxValue = 100f;
        healthBar.interactable = false;

        GameObject background = CreateBarPart(barObject.transform, "Background",
            new Color(0.18f, 0.18f, 0.18f, 0.9f));
        Stretch(background.GetComponent<RectTransform>());

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(barObject.transform, false);
        RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = new Vector2(4, 4);
        fillAreaRect.offsetMax = new Vector2(-4, -4);

        GameObject fill = CreateBarPart(fillArea.transform, "Fill",
            new Color(0.15f, 0.75f, 0.28f, 1f));
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;
        healthBar.fillRect = fillRect;
        healthBar.targetGraphic = fill.GetComponent<Image>();
    }

    private static Text CreateText(Transform parent, string name, Vector2 anchoredPosition,
        Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;

        Text text = obj.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private static GameObject CreateBarPart(Transform parent, string name, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<Image>().color = color;
        return obj;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
