#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Lightweight project-structure check. This checks source-file presence only;
/// it does not compile scripts, validate scene references, or build an APK.
/// </summary>
public static class JavanrudProjectValidator
{
    private static readonly string[] RequiredScripts =
    {
        "Assets/Scripts/UI/JavanrudMainMenu.cs",
        "Assets/Scripts/UI/VehicleHud.cs",
        "Assets/Scripts/Core/JavanrudGameBootstrap.cs",
        "Assets/Scripts/Vehicles/CarDriveController.cs",
        "Assets/Scripts/Vehicles/VehicleDamageSystem.cs",
        "Assets/Scripts/Garage/VehicleGarageManager.cs",
        "Assets/Scripts/World/DrivingAudioManager.cs",
        "Assets/Scripts/World/JavanrudGraphicsEnvironment.cs",
        "Assets/Editor/JavanrudOsmMapImporter.cs",
        "Assets/Editor/JavanrudOsmValidator.cs"
    };

    [MenuItem("Javanrud/Check Project Setup")]
    public static void CheckProjectSetup()
    {
        var missing = new List<string>();
        foreach (string path in RequiredScripts)
            if (!System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath, path.Substring("Assets/".Length))))
                missing.Add(path);

        string osmPath = System.IO.Path.Combine(Application.dataPath, "StreamingAssets/javanrud.osm");
        bool mapExists = System.IO.File.Exists(osmPath);
        string report = "اسکریپت‌های ضروری پیدا شده: " + (RequiredScripts.Length - missing.Count) +
                        " از " + RequiredScripts.Length +
                        "\nفایل نقشه OSM: " + (mapExists ? "پیدا شد" : "وجود ندارد");

        if (missing.Count > 0)
            report += "\n\nفایل‌های گمشده:\n- " + string.Join("\n- ", missing.ToArray());

        report += "\n\nاین بررسی فقط وجود فایل‌ها را می‌سنجد؛ کامپایل، اتصال صحنه و ساخت APK را آزمایش نمی‌کند.";
        Debug.Log("Javanrud project setup check\n" + report);
        EditorUtility.DisplayDialog("بررسی پروژه جوانرود", report, "باشه");
    }
}
#endif
