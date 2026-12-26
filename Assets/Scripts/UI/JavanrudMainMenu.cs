using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Builds a simple touch-friendly runtime menu. Add this component to an
/// active scene object and assign the optional events in the Inspector.
/// Requires Unity UI (com.unity.ugui).
/// </summary>
public class JavanrudMainMenu : MonoBehaviour
{
    [Header("Scene actions")]
    public UnityEvent onStartFreeDrive = new UnityEvent();
    public UnityEvent onOpenGarage = new UnityEvent();
    public UnityEvent onExitGame = new UnityEvent();

    [Header("Audio (music remains disabled)")]
    [Range(0f, 1f)] public float engineAndEnvironmentVolume = 1f;

    private Canvas canvas;
    private GameObject settingsPanel;

    private void Start()
    {
        AudioListener.volume = engineAndEnvironmentVolume;
        BuildMenu();
    }

    private void BuildMenu()
    {
        GameObject canvasObject = new GameObject("JavanrudMainMenuCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);

        GameObject panel = MakePanel(canvas.transform, "MainPanel");
        AddLabel(panel.transform, "رانندگی در جوانرود", 54, new Vector2(0, 650), new Vector2(850, 120));
        AddButton(panel.transform, "شروع رانندگی آزاد", new Vector2(0, 350), () =>
        {
            canvas.gameObject.SetActive(false);
            onStartFreeDrive.Invoke();
        });
        AddButton(panel.transform, "گاراژ و انتخاب ماشین", new Vector2(0, 170), () => onOpenGarage.Invoke());
        AddButton(panel.transform, "تنظیمات", new Vector2(0, -10), ShowSettings);
        AddButton(panel.transform, "خروج", new Vector2(0, -190), () =>
        {
            onExitGame.Invoke();
            Application.Quit();
        });

        settingsPanel = MakePanel(canvas.transform, "SettingsPanel");
        settingsPanel.SetActive(false);
        AddLabel(settingsPanel.transform, "تنظیمات بازی", 48, new Vector2(0, 570), new Vector2(800, 100));
        AddLabel(settingsPanel.transform, "موسیقی پس‌زمینه: خاموش", 32, new Vector2(0, 350), new Vector2(800, 80));
        AddLabel(settingsPanel.transform, "صدای موتور و محیط", 30, new Vector2(0, 210), new Vector2(800, 70));
        Slider volume = MakeSlider(settingsPanel.transform, new Vector2(0, 100));
        volume.value = engineAndEnvironmentVolume;
        volume.onValueChanged.AddListener(v =>
        {
            engineAndEnvironmentVolume = v;
            AudioListener.volume = v;
        });
        AddLabel(settingsPanel.transform, "کیفیت گرافیک", 30, new Vector2(0, -40), new Vector2(800, 70));
        AddButton(settingsPanel.transform, "کم", new Vector2(-250, -150), () => QualitySettings.SetQualityLevel(0, true));
        AddButton(settingsPanel.transform, "متوسط", new Vector2(0, -150), () => QualitySettings.SetQualityLevel(Mathf.Min(2, QualitySettings.names.Length - 1), true));
        AddButton(settingsPanel.transform, "بالا", new Vector2(250, -150), () => QualitySettings.SetQualityLevel(QualitySettings.names.Length - 1, true));
        AddButton(settingsPanel.transform, "بازگشت", new Vector2(0, -370), () => settingsPanel.SetActive(false));
    }

    private void ShowSettings()
    {
        settingsPanel.SetActive(true);
    }

    private static GameObject MakePanel(Transform parent, string name)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        obj.GetComponent<Image>().color = new Color(0.06f, 0.08f, 0.11f, 0.96f);
        return obj;
    }

    private static void AddLabel(Transform parent, string value, int size, Vector2 position, Vector2 dimensions)
    {
        GameObject obj = new GameObject("Label", typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        Text text = obj.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
    }

    private static void AddButton(Transform parent, string caption, Vector2 position, UnityAction action)
    {
        GameObject obj = new GameObject("Button_" + caption, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(620, 115);
        Image image = obj.GetComponent<Image>();
        image.color = new Color(0.12f, 0.42f, 0.32f, 1f);
        Button button = obj.GetComponent<Button>();
        button.onClick.AddListener(action);

        GameObject label = new GameObject("Text", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(obj.transform, false);
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;
        Text text = label.GetComponent<Text>();
        text.text = caption;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 32;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
    }

    private static Slider MakeSlider(Transform parent, Vector2 position)
    {
        GameObject obj = new GameObject("VolumeSlider", typeof(RectTransform), typeof(Slider));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(600, 50);
        Slider slider = obj.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        return slider;
    }
}
