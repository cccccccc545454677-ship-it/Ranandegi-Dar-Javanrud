#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>Creates colored, low-detail prototype vehicle variants from the blockout car.</summary>
public static class JavanrudVehicleCatalogBuilder
{
    public static GameObject[] BuildVariants(GameObject basePrefab)
    {
        string[] names = { "Prototype_Iranian_Sedan", "Prototype_Iranian_Hatchback",
            "Prototype_Foreign_SUV", "Prototype_Foreign_Sedan" };
        string[] labels = { "سدان ایرانی آزمایشی", "هاچ‌بک ایرانی آزمایشی",
            "شاسی‌بلند خارجی آزمایشی", "سدان خارجی آزمایشی" };
        Color[] colors = { new Color(.72f,.72f,.68f), new Color(.12f,.42f,.25f),
            new Color(.12f,.16f,.2f), new Color(.62f,.12f,.1f) };
        Vector3[] bodyScales = { new Vector3(1.9f,.65f,4.1f), new Vector3(1.82f,.62f,3.55f),
            new Vector3(2.05f,.82f,4.35f), new Vector3(1.92f,.62f,4.35f) };
        Vector3[] cabinScales = { new Vector3(1.55f,.7f,1.9f), new Vector3(1.52f,.68f,1.75f),
            new Vector3(1.68f,.9f,2.25f), new Vector3(1.58f,.72f,2.05f) };
        GameObject[] result = new GameObject[names.Length + 1];
        result[0] = basePrefab;

        for (int i = 0; i < names.Length; i++)
        {
            string path = "Assets/Prefabs/" + names[i] + ".prefab";
            GameObject root = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(basePrefab));
            root.name = labels[i];
            Transform body = root.transform.Find("Body");
            Transform cabin = root.transform.Find("Cabin");
            if (body != null)
            {
                body.localScale = bodyScales[i];
                Renderer renderer = body.GetComponent<Renderer>();
                if (renderer != null) renderer.sharedMaterial = MakePaint(names[i] + "_Paint", colors[i]);
            }
            if (cabin != null) cabin.localScale = cabinScales[i];
            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
            result[i + 1] = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
        return result;
    }

    private static Material MakePaint(string name, Color color)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Standard"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }
}
#endif
