#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Generates a playable prototype blockout scene and a primitive test car.
/// This is scaffolding only: it does not create authentic city geometry,
/// high-quality vehicle assets, OSM data, or guarantee a successful APK build.
/// </summary>
public static class JavanrudPrototypeBuilder
{
    private const string ScenePath = "Assets/Scenes/JavanrudPrototype.unity";
    private const string PrefabPath = "Assets/Prefabs/PrototypeCar.prefab";

    [MenuItem("Javanrud/Build Prototype Scene")]
    public static void BuildPrototypeScene()
    {
        EnsureFolder("Assets/Scenes");
        EnsureFolder("Assets/Prefabs");
        EnsureFolder("Assets/Materials");

        Material road = MakeMaterial("Prototype_Road", new Color(.16f, .17f, .18f));
        Material ground = MakeMaterial("Prototype_Ground", new Color(.28f, .38f, .24f));
        Material building = MakeMaterial("Prototype_Building", new Color(.62f, .59f, .52f));
        Material carPaint = MakeMaterial("Prototype_CarPaint", new Color(.08f, .25f, .72f));
        Material tire = MakeMaterial("Prototype_Tire", new Color(.035f, .035f, .04f));

        GameObject carPrefab = CreateCarPrefab(carPaint, tire);
        GameObject[] vehiclePrefabs = JavanrudVehicleCatalogBuilder.BuildVariants(carPrefab);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(.62f, .62f, .62f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.68f, .75f, .82f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 90f;
        RenderSettings.fogEndDistance = 260f;

        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        GameObject graphicsObject = new GameObject("JavanrudGraphicsEnvironment");
        JavanrudGraphicsEnvironment graphics = graphicsObject.AddComponent<JavanrudGraphicsEnvironment>();
        SerializedObject graphicsSO = new SerializedObject(graphics);
        graphicsSO.FindProperty("sun").objectReferenceValue = light;
        graphicsSO.ApplyModifiedPropertiesWithoutUndo();

        GameObject groundObject = GameObject.CreatePrimitive(PrimitiveType.Plane);
        groundObject.name = "PrototypeGround_NOT_REAL_MAP";
        groundObject.transform.localScale = new Vector3(45f, 1f, 45f);
        groundObject.GetComponent<Renderer>().sharedMaterial = ground;

        // Generic road cross only: deliberately not represented as real Javanrud streets.
        CreateRoad("PrototypeRoad_NorthSouth", new Vector3(0f, .03f, 0f),
            new Vector3(12f, .12f, 900f), road);
        CreateRoad("PrototypeRoad_EastWest", new Vector3(0f, .04f, 0f),
            new Vector3(900f, .12f, 12f), road);

        for (int i = 0; i < 10; i++)
        {
            float side = i % 2 == 0 ? -1f : 1f;
            float z = (i / 2) * 55f - 220f;
            CreateBuilding("BlockoutBuilding_" + i,
                new Vector3(side * 28f, 5f, z),
                new Vector3(18f + (i % 3) * 3f, 10f + (i % 4) * 2f, 20f), building);
        }

        GameObject mapSettings = new GameObject("JavanrudMapSettings");
        mapSettings.AddComponent<JavanrudMapSettings>();

        GameObject spawn = new GameObject("VehicleSpawnPoint");
        spawn.transform.position = new Vector3(0f, .8f, -15f);
        spawn.transform.rotation = Quaternion.identity;

        GameObject garageObject = new GameObject("VehicleGarageManager");
        VehicleGarageManager garage = garageObject.AddComponent<VehicleGarageManager>();
        garage.spawnPoint = spawn.transform;
        garage.vehicles = new GarageVehicle[] {
            new GarageVehicle { displayName = "خودروی آزمایشی", vehiclePrefab = vehiclePrefabs[0], price = 0 },
            new GarageVehicle { displayName = "سدان ایرانی آزمایشی", vehiclePrefab = vehiclePrefabs[1], price = 0 },
            new GarageVehicle { displayName = "هاچ‌بک ایرانی آزمایشی", vehiclePrefab = vehiclePrefabs[2], price = 0 },
            new GarageVehicle { displayName = "شاسی‌بلند خارجی آزمایشی", vehiclePrefab = vehiclePrefabs[3], price = 0 },
            new GarageVehicle { displayName = "سدان خارجی آزمایشی", vehiclePrefab = vehiclePrefabs[4], price = 0 }
        };

        GameObject audioObject = new GameObject("DrivingAudioManager");
        audioObject.AddComponent<DrivingAudioManager>();
        GameObject silenceObject = new GameObject("JavanrudAudioSilencer");
        silenceObject.AddComponent<JavanrudAudioSilencer>();
        GameObject optimizerObject = new GameObject("JavanrudMobileOptimizer");
        optimizerObject.AddComponent<JavanrudMobileOptimizer>();

        GameObject menuObject = new GameObject("JavanrudMainMenu");
        menuObject.AddComponent<JavanrudMainMenu>();

        GameObject bootstrapObject = new GameObject("JavanrudGameBootstrap");
        JavanrudGameBootstrap bootstrap = bootstrapObject.AddComponent<JavanrudGameBootstrap>();
        SerializedObject bootstrapSO = new SerializedObject(bootstrap);
        bootstrapSO.FindProperty("garage").objectReferenceValue = garage;
        bootstrapSO.ApplyModifiedPropertiesWithoutUndo();

        GameObject hudObject = new GameObject("VehicleHud");
        hudObject.AddComponent<VehicleHud>();
        GameObject attributionObject = new GameObject("JavanrudMapAttributionUI");
        attributionObject.AddComponent<JavanrudMapAttributionUI>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 65f;
        cameraObject.AddComponent<AudioListener>();
        JavanrudFollowCamera follow = cameraObject.AddComponent<JavanrudFollowCamera>();
        follow.target = spawn.transform;
        cameraObject.transform.position = new Vector3(0f, 6f, -25f);
        cameraObject.transform.rotation = Quaternion.Euler(12f, 0f, 0f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddSceneToBuildSettings(ScenePath);
        ConfigureAndroidPlayerSettings();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("پروژه جوانرود",
            "صحنه آزمایشی ساخته شد و به Build Settings اضافه شد.\\n\\n" +
            "توجه: جاده‌ها و ساختمان‌ها فقط بلوک‌بندی آزمایشی هستند، نه نقشه واقعی جوانرود. " +
            "خودروها، کابین و صداها نمونه آزمایشی هستند؛ فایل‌های صوتی واقعی و مدل‌های نهایی هنوز لازم‌اند.",
            "باشه");
    }

    private static GameObject CreateCarPrefab(Material paint, Material tire)
    {
        GameObject root = new GameObject("PrototypeCar");
        Rigidbody body = root.AddComponent<Rigidbody>();
        body.mass = 1250f;
        body.drag = .03f;
        body.angularDrag = .5f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        GameObject shell = GameObject.CreatePrimitive(PrimitiveType.Cube);
        shell.name = "Body";
        shell.transform.SetParent(root.transform, false);
        shell.transform.localPosition = new Vector3(0f, .75f, 0f);
        shell.transform.localScale = new Vector3(1.9f, .65f, 4.1f);
        shell.GetComponent<Renderer>().sharedMaterial = paint;

        GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cabin.name = "Cabin";
        cabin.transform.SetParent(root.transform, false);
        cabin.transform.localPosition = new Vector3(0f, 1.35f, -.15f);
        cabin.transform.localScale = new Vector3(1.55f, .7f, 1.9f);
        cabin.GetComponent<Renderer>().sharedMaterial = paint;

        CreateCabinInterior(root.transform);
        WheelCollider fl = MakeWheelCollider(root.transform, "WheelCollider_FL", -.92f, .38f, 1.35f);
        WheelCollider fr = MakeWheelCollider(root.transform, "WheelCollider_FR", .92f, .38f, 1.35f);
        WheelCollider rl = MakeWheelCollider(root.transform, "WheelCollider_RL", -.92f, .38f, -1.35f);
        WheelCollider rr = MakeWheelCollider(root.transform, "WheelCollider_RR", .92f, .38f, -1.35f);
        Transform flv = MakeWheelVisual(root.transform, "Wheel_FL", -.92f, .38f, 1.35f, tire);
        Transform frv = MakeWheelVisual(root.transform, "Wheel_FR", .92f, .38f, 1.35f, tire);
        Transform rlv = MakeWheelVisual(root.transform, "Wheel_RL", -.92f, .38f, -1.35f, tire);
        Transform rrv = MakeWheelVisual(root.transform, "Wheel_RR", .92f, .38f, -1.35f, tire);

        CarDriveController drive = root.AddComponent<CarDriveController>();
        root.AddComponent<VehicleDamageSystem>();
        root.AddComponent<VehicleFuelTank>();
        root.AddComponent<VehicleLightsController>();
        CreateVehicleLights(root.transform);
        root.AddComponent<MobileDrivingControls>();
        SerializedObject so = new SerializedObject(drive);
        so.FindProperty("frontLeft").objectReferenceValue = fl;
        so.FindProperty("frontRight").objectReferenceValue = fr;
        so.FindProperty("rearLeft").objectReferenceValue = rl;
        so.FindProperty("rearRight").objectReferenceValue = rr;
        so.FindProperty("frontLeftVisual").objectReferenceValue = flv;
        so.FindProperty("frontRightVisual").objectReferenceValue = frv;
        so.FindProperty("rearLeftVisual").objectReferenceValue = rlv;
        so.FindProperty("rearRightVisual").objectReferenceValue = rrv;
        so.FindProperty("carBody").objectReferenceValue = body;
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static void CreateVehicleLights(Transform root)
    {
        CreateLamp(root, "Headlight_Left", new Vector3(-0.62f, 0.82f, 2.08f),
            Quaternion.Euler(4f, -5f, 0f), 32f, 22f, 18f, true);
        CreateLamp(root, "Headlight_Right", new Vector3(0.62f, 0.82f, 2.08f),
            Quaternion.Euler(4f, 5f, 0f), 32f, 22f, 18f, true);
        CreateLamp(root, "TailLight_Left", new Vector3(-0.62f, 0.82f, -2.08f),
            Quaternion.Euler(0f, 180f, 0f), 5f, 4f, 5f, false);
        CreateLamp(root, "TailLight_Right", new Vector3(0.62f, 0.82f, -2.08f),
            Quaternion.Euler(0f, 180f, 0f), 5f, 4f, 5f, false);
    }

    private static void CreateLamp(Transform parent, string name, Vector3 position,
        Quaternion rotation, float intensity, float range, float angle, bool headlight)
    {
        GameObject lamp = new GameObject(name);
        lamp.transform.SetParent(parent, false);
        lamp.transform.localPosition = position;
        lamp.transform.localRotation = rotation;
        Light light = lamp.AddComponent<Light>();
        light.type = LightType.Spot;
        light.intensity = intensity;
        light.range = range;
        light.spotAngle = angle;
        light.color = headlight ? new Color(1f, .94f, .78f) : new Color(1f, .08f, .04f);
        light.enabled = !headlight;
    }

    private static void CreateIndicator(Transform parent, string name, Vector3 position)
    {
        GameObject lamp = new GameObject(name);
        lamp.transform.SetParent(parent, false);
        lamp.transform.localPosition = position;
        Light light = lamp.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.42f, 0.04f);
        light.intensity = 5f;
        light.range = 3f;
        light.enabled = false;
    }

    private static WheelCollider MakeWheelCollider(Transform parent, string name, float x, float y, float z)
    {
        GameObject wheel = new GameObject(name);
        wheel.transform.SetParent(parent, false);
        wheel.transform.localPosition = new Vector3(x, y, z);
        WheelCollider collider = wheel.AddComponent<WheelCollider>();
        collider.radius = .36f;
        collider.suspensionDistance = .18f;
        collider.mass = 20f;
        return collider;
    }

    private static Transform MakeWheelVisual(Transform parent, string name,
        float x, float y, float z, Material material)
    {
        GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wheel.name = name;
        wheel.transform.SetParent(parent, false);
        wheel.transform.localPosition = new Vector3(x, y, z);
        wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        wheel.transform.localScale = new Vector3(.72f, .22f, .72f);
        wheel.GetComponent<Renderer>().sharedMaterial = material;
        return wheel.transform;
    }

    private static void CreateRoad(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = name;
        road.transform.position = position;
        road.transform.localScale = scale;
        road.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static void CreateBuilding(string name, Vector3 position, Vector3 scale, Material material)
    {
        GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
        building.name = name;
        building.transform.position = position;
        building.transform.localScale = scale;
        building.GetComponent<Renderer>().sharedMaterial = material;
    }

    private static Material MakeMaterial(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Standard");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }

    private static void AddSceneToBuildSettings(string scenePath)
    {
        var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == scenePath);
        scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    private static void ConfigureAndroidPlayerSettings()
    {
        PlayerSettings.companyName = "Javanrud Studio";
        PlayerSettings.productName = "رانندگی در جوانرود";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.javanrud.driving");
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Medium);
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.runInBackground = false;
    }

    [MenuItem("Javanrud/Build Android APK (requires Android module)")]
    public static void BuildAndroidApk()
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
        {
            EditorUtility.DisplayDialog("Android Build",
                "ماژول Android Build Support نصب یا فعال نیست. از Unity Hub آن را نصب کن.", "باشه");
            return;
        }
        if (EditorBuildSettings.scenes.Length == 0)
        {
            EditorUtility.DisplayDialog("Android Build", "ابتدا Build Prototype Scene را اجرا کن.", "باشه");
            return;
        }

        string output = EditorUtility.SaveFilePanel("ذخیره APK", "", "RanandegiDarJavanrud.apk", "apk");
        if (string.IsNullOrEmpty(output)) return;

        BuildPlayerOptions options = new BuildPlayerOptions();
        options.scenes = System.Array.ConvertAll(
            System.Array.FindAll(EditorBuildSettings.scenes, s => s.enabled), s => s.path);
        options.locationPathName = output;
        options.target = BuildTarget.Android;
        options.options = BuildOptions.None;

        BuildPipeline.BuildPlayer(options);
        EditorUtility.DisplayDialog("Android Build",
            "فرایند ساخت تمام شد. نتیجه را در پنجره Build گزارش Unity بررسی کن.", "باشه");
    }
}
#endif
