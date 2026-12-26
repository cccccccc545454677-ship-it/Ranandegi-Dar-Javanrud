using UnityEngine;
using UnityEngine.UI;

/// <summary>Visible OpenStreetMap attribution for the imported city map.</summary>
public class JavanrudMapAttributionUI : MonoBehaviour
{
    private void Start()
    {
        GameObject canvasObject = new GameObject("OSMAttributionCanvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject label = new GameObject("OSMAttribution",
            typeof(RectTransform), typeof(Text));
        label.transform.SetParent(canvasObject.transform, false);
        RectTransform rect = label.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(18f, 16f);
        rect.sizeDelta = new Vector2(700f, 34f);

        Text text = label.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 18;
        text.alignment = TextAnchor.MiddleLeft;
        text.color = Color.white;
        text.text = "Map data © OpenStreetMap contributors • ODbL 1.0";
        text.raycastTarget = false;
    }
}
