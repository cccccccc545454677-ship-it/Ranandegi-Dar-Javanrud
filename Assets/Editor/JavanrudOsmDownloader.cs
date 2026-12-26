#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>Downloads a bounded OpenStreetMap extract for Javanrud from Overpass.</summary>
[InitializeOnLoad]
public static class JavanrudOsmDownloader
{
    private const string Endpoint = "https://overpass-api.de/api/interpreter";
    private const string OutputPath = "Assets/StreamingAssets/javanrud.osm";
    private const string Query =
        "[out:xml][timeout:180];(" +
        "way[highway](34.70,46.35,34.92,46.65);" +
        "way[building](34.70,46.35,34.92,46.65);" +
        "node[place~\"^(town|village|hamlet)$\"](34.70,46.35,34.92,46.65);" +
        "way[place~\"^(town|village|hamlet)$\"](34.70,46.35,34.92,46.65);" +
        "nwr[amenity~\"^(fuel|car_repair|parking)$\"](34.70,46.35,34.92,46.65);" +
        "nwr[shop=car_repair](34.70,46.35,34.92,46.65);" +
        ");(._;>;);out body;";

    private static UnityWebRequest request;
    private static double startedAt;

    [MenuItem("Javanrud/Download Real OSM Data")]
    public static void Download()
    {
        if (request != null) { Debug.LogWarning("OSM download is already running."); return; }
        if (!EditorUtility.DisplayDialog("دانلود نقشه جوانرود",
            "داده‌های آزاد OpenStreetMap برای محدوده شهر و اطراف دریافت می‌شود. اتصال اینترنت لازم است.\n\n" +
            "محدوده تقریبی: جوانرود و روستاهای اطراف. داده‌ها ممکن است همه ساختمان‌ها یا مسیرها را نداشته باشند.",
            "شروع دانلود", "انصراف")) return;

        Directory.CreateDirectory("Assets/StreamingAssets");
        WWWForm form = new WWWForm();
        form.AddField("data", Query);
        request = UnityWebRequest.Post(Endpoint, form);
        request.timeout = 210;
        startedAt = EditorApplication.timeSinceStartup;
        request.SendWebRequest();
        EditorApplication.update += Poll;
        EditorUtility.DisplayProgressBar("نقشه جوانرود", "در حال دریافت داده از OpenStreetMap...", 0.1f);
    }

    private static void Poll()
    {
        if (request == null) { EditorApplication.update -= Poll; EditorUtility.ClearProgressBar(); return; }
        float progress = request.downloadProgress;
        EditorUtility.DisplayProgressBar("نقشه جوانرود",
            "دریافت اطلاعات نقشه... " + Mathf.RoundToInt(progress * 100f) + "%",
            Mathf.Clamp01(progress));
        if (!request.isDone && EditorApplication.timeSinceStartup - startedAt < 215) return;

        EditorApplication.update -= Poll;
        EditorUtility.ClearProgressBar();
        string error = request.error;
        string data = request.downloadHandler == null ? "" : request.downloadHandler.text;
        long status = request.responseCode;
        request.Dispose();
        request = null;

        if (!string.IsNullOrEmpty(error) || status < 200 || status >= 300 ||
            string.IsNullOrWhiteSpace(data) || !data.TrimStart().StartsWith("<?xml") &&
            !data.TrimStart().StartsWith("<osm"))
        {
            EditorUtility.DisplayDialog("خطا در دانلود نقشه",
                "دریافت نقشه موفق نبود. اینترنت یا محدودیت سرور Overpass را بررسی کن.\n" +
                (string.IsNullOrEmpty(error) ? "HTTP " + status : error), "باشه");
            return;
        }

        File.WriteAllText(OutputPath, data);
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("دانلود نقشه تمام شد",
            "فایل نقشه ذخیره شد:\n" + OutputPath +
            "\n\nحالا گزینه Javanrud > Validate OSM Map File و سپس Import OSM XML Map را اجرا کن.",
            "باشه");
    }
}
#endif
