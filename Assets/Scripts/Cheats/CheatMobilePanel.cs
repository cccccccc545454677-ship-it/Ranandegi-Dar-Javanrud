using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Creates a touch-friendly cheat panel at runtime.
/// Add this component to a scene object and assign the scene's CheatManager.
/// Requires Unity UI (com.unity.ugui).
/// </summary>
public class CheatMobilePanel : MonoBehaviour
{
    [SerializeField] private CheatManager cheatManager;
    [SerializeField] private KeyCode editorToggleKey = KeyCode.F8;

    private Canvas canvas;
    private GameObject panel;
    private InputField codeInput;
    private Text statusText;
    private Font uiFont;

    private void Start()
    {
        if (cheatManager == null)
            cheatManager = FindObjectOfType<CheatManager>();

        uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        CreateCanvas();
        CreatePanel();
        panel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(editorToggleKey))
            TogglePanel();
    }

    public void TogglePanel()
    {
        if (panel != null)
            panel.SetActive(!panel.activeSelf);
    }

    private void CreateCanvas()
    {
        GameObject canvasObject = new GameObject("CheatMobileCanvas");
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
        canvasObject.GetComponent<CanvasScaler>().matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventObject = new GameObject("EventSystem");
            eventObject.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        GameObject openButton = MakeButton("CheatOpenButton", "رمزها", canvas.transform,
            new Vector2(0.86f, 0.12f), new Vector2(190, 90));
        openButton.GetComponent<Button>().onClick.AddListener(TogglePanel);
    }

    private void CreatePanel()
    {
        panel = MakeRect("CheatPanel", canvas.transform, new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(900, 1180));
        Image background = panel.AddComponent<Image>();
        background.color = new Color(0.06f, 0.07f, 0.09f, 0.97f);

        MakeText("عنوان رمزها", panel.transform, new Vector2(0.5f, 0.94f),
            new Vector2(800, 90), 48, TextAnchor.MiddleCenter);

        codeInput = MakeInput(panel.transform, new Vector2(0.5f, 0.82f), new Vector2(720, 105));
        GameObject apply = MakeButton("ApplyCodeButton", "فعال‌سازی رمز", panel.transform,
            new Vector2(0.5f, 0.70f), new Vector2(430, 100));
        apply.GetComponent<Button>().onClick.AddListener(ApplyEnteredCode);

        statusText = MakeText("پیام", panel.transform, new Vector2(0.5f, 0.60f),
            new Vector2(780, 80), 30, TextAnchor.MiddleCenter);
        statusText.text = "رمز را به انگلیسی وارد کنید";

        Text categories = MakeText("راهنمای رمزها", panel.transform, new Vector2(0.5f, 0.36f),
            new Vector2(780, 360), 27, TextAnchor.MiddleCenter);
        categories.text = "ماشین: COMET ، RAPIDGT ، VINEWOOD\n" +
            "موتور و وسیله: ROCKET ، BANDIT ، BUZZOFF\n" +
            "بازیکن: PAINKILLER ، TURTLE ، TOOLUP\n" +
            "حرکت: HOPTOIT ، CATCHME ، SKYDIVE\n" +
            "محیط: MAKEITRAIN ، SNOWDAY ، SLOWMO";

        GameObject close = MakeButton("CloseCheatPanel", "بستن", panel.transform,
            new Vector2(0.5f, 0.10f), new Vector2(300, 85));
        close.GetComponent<Button>().onClick.AddListener(TogglePanel);
    }

    private void ApplyEnteredCode()
    {
        if (cheatManager == null)
        {
            statusText.text = "CheatManager در صحنه پیدا نشد";
            return;
        }

        string code = codeInput.text.Trim().ToUpperInvariant();
        bool activated = cheatManager.ApplyCode(code);
        statusText.text = activated ? "رمز ثبت شد: " + code : "این رمز شناخته نشد";
        if (activated)
            codeInput.text = "";
    }

    private GameObject MakeRect(string objectName, Transform parent, Vector2 anchor,
        Vector2 pivot, Vector2 size)
    {
        GameObject obj = new GameObject(objectName, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.sizeDelta = size;
        return obj;
    }

    private Text MakeText(string value, Transform parent, Vector2 anchor,
        Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject obj = MakeRect("Text_" + value, parent, anchor, new Vector2(0.5f, 0.5f), size);
        Text text = obj.AddComponent<Text>();
        text.font = uiFont;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = alignment;
        text.text = value;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    private GameObject MakeButton(string objectName, string label, Transform parent,
        Vector2 anchor, Vector2 size)
    {
        GameObject obj = MakeRect(objectName, parent, anchor, new Vector2(0.5f, 0.5f), size);
        Image image = obj.AddComponent<Image>();
        image.color = new Color(0.12f, 0.42f, 0.30f, 1f);
        Button button = obj.AddComponent<Button>();
        button.targetGraphic = image;
        Text text = MakeText(label, obj.transform, new Vector2(0.5f, 0.5f),
            size - new Vector2(20, 10), 34, TextAnchor.MiddleCenter);
        text.raycastTarget = false;
        return obj;
    }

    private InputField MakeInput(Transform parent, Vector2 anchor, Vector2 size)
    {
        GameObject obj = MakeRect("CheatCodeInput", parent, anchor,
            new Vector2(0.5f, 0.5f), size);
        Image image = obj.AddComponent<Image>();
        image.color = Color.white;
        InputField input = obj.AddComponent<InputField>();
        Text text = MakeText("", obj.transform, new Vector2(0.5f, 0.5f),
            size - new Vector2(30, 20), 38, TextAnchor.MiddleCenter);
        text.color = Color.black;
        input.textComponent = text;
        Text placeholder = MakeText("مثلاً COMET", obj.transform,
            new Vector2(0.5f, 0.5f), size - new Vector2(30, 20), 34,
            TextAnchor.MiddleCenter);
        placeholder.color = new Color(0.35f, 0.35f, 0.35f, 0.8f);
        input.placeholder = placeholder;
        input.characterLimit = 32;
        input.contentType = InputField.ContentType.Standard;
        return input;
    }
}
