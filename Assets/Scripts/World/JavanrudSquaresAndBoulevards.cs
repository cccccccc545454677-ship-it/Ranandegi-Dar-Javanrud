using UnityEngine;

/// <summary>
/// Creates configurable placeholder roundabouts and divided boulevard sections.
/// Assign surveyed Unity-space positions in the Inspector, then use the context menu.
/// Replace primitive geometry/materials with detailed meshes before release.
/// </summary>
public class JavanrudSquaresAndBoulevards : MonoBehaviour
{
    [System.Serializable]
    public class Roundabout
    {
        public string name = "Roundabout";
        public Vector3 centre;
        [Min(3f)] public float outerRadius = 18f;
        [Min(1f)] public float roadWidth = 8f;
        [Min(1f)] public float islandRadius = 8f;
        [Min(0.1f)] public float roadThickness = 0.18f;
        [Range(12, 96)] public int segments = 48;
    }

    [System.Serializable]
    public class Boulevard
    {
        public string name = "Boulevard";
        public Vector3 start;
        public Vector3 end = new Vector3(0f, 0f, 100f);
        [Min(4f)] public float totalWidth = 22f;
        [Min(0.5f)] public float medianWidth = 2f;
        [Min(0.1f)] public float roadThickness = 0.18f;
        [Min(0.1f)] public float medianHeight = 0.25f;
    }

    [Header("Map data: enter surveyed positions from the Javanrud map")]
    public Roundabout[] roundabouts;
    public Boulevard[] boulevards;

    [Header("Materials")]
    public Material asphaltMaterial;
    public Material islandMaterial;
    public Material medianMaterial;

    [ContextMenu("Build Javanrud Squares And Boulevards")]
    public void Build()
    {
        Transform old = transform.Find("GeneratedSquaresAndBoulevards");
        if (old != null) DestroyImmediate(old.gameObject);

        GameObject generated = new GameObject("GeneratedSquaresAndBoulevards");
        Transform root = generated.transform;
        root.SetParent(transform, false);

        if (roundabouts != null)
            foreach (Roundabout item in roundabouts)
                if (item != null) BuildRoundabout(root, item);

        if (boulevards != null)
            foreach (Boulevard item in boulevards)
                if (item != null) BuildBoulevard(root, item);

        Debug.Log("Generated configured roundabouts and boulevards. These are geometry placeholders; verify positions and dimensions against the real city map.");
    }

    private void BuildRoundabout(Transform root, Roundabout data)
    {
        int count = Mathf.Max(12, data.segments);
        float radius = Mathf.Max(data.islandRadius + data.roadWidth, data.outerRadius);
        float ringRadius = data.islandRadius + data.roadWidth * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float a0 = i * Mathf.PI * 2f / count;
            float a1 = (i + 1) * Mathf.PI * 2f / count;
            Vector3 p0 = data.centre + new Vector3(Mathf.Cos(a0) * ringRadius, 0f, Mathf.Sin(a0) * ringRadius);
            Vector3 p1 = data.centre + new Vector3(Mathf.Cos(a1) * ringRadius, 0f, Mathf.Sin(a1) * ringRadius);
            CreateSegment(root, data.name + "_Ring_" + i, p0, p1, data.roadWidth, data.roadThickness, asphaltMaterial);
        }

        GameObject island = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        island.name = data.name + "_Central_Island";
        island.transform.SetParent(root, false);
        island.transform.position = data.centre + Vector3.up * (data.roadThickness * 0.5f);
        island.transform.localScale = new Vector3(data.islandRadius * 2f, 0.35f, data.islandRadius * 2f);
        SetMaterial(island, islandMaterial);

        // A low circular curb makes the central island visible in the prototype.
        GameObject curb = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        curb.name = data.name + "_Island_Curb";
        curb.transform.SetParent(root, false);
        curb.transform.position = data.centre + Vector3.up * 0.35f;
        curb.transform.localScale = new Vector3(data.islandRadius * 2.08f, 0.12f, data.islandRadius * 2.08f);
        SetMaterial(curb, medianMaterial);
    }

    private void BuildBoulevard(Transform root, Boulevard data)
    {
        Vector3 delta = data.end - data.start;
        delta.y = 0f;
        float length = delta.magnitude;
        if (length < 1f) return;

        Vector3 direction = delta.normalized;
        Vector3 side = Vector3.Cross(Vector3.up, direction).normalized;
        float laneWidth = Mathf.Max(1f, (data.totalWidth - data.medianWidth) * 0.5f);
        Vector3 middle = (data.start + data.end) * 0.5f;

        Vector3 leftOffset = -side * (data.medianWidth * 0.5f + laneWidth * 0.5f);
        Vector3 rightOffset = side * (data.medianWidth * 0.5f + laneWidth * 0.5f);

        CreateSegment(root, data.name + "_Left_Carriageway",
            data.start + leftOffset, data.end + leftOffset,
            laneWidth, data.roadThickness, asphaltMaterial);
        CreateSegment(root, data.name + "_Right_Carriageway",
            data.start + rightOffset, data.end + rightOffset,
            laneWidth, data.roadThickness, asphaltMaterial);

        GameObject median = GameObject.CreatePrimitive(PrimitiveType.Cube);
        median.name = data.name + "_Central_Median";
        median.transform.SetParent(root, false);
        median.transform.position = middle + Vector3.up * (data.medianHeight * 0.5f);
        median.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        median.transform.localScale = new Vector3(data.medianWidth, data.medianHeight, length);
        SetMaterial(median, medianMaterial);
    }

    private void CreateSegment(Transform root, string objectName, Vector3 start, Vector3 end,
        float width, float thickness, Material material)
    {
        Vector3 delta = end - start;
        delta.y = 0f;
        if (delta.sqrMagnitude < 0.001f) return;

        GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        segment.name = objectName;
        segment.transform.SetParent(root, false);
        segment.transform.position = (start + end) * 0.5f;
        segment.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        segment.transform.localScale = new Vector3(width, thickness, delta.magnitude);
        SetMaterial(segment, material);
    }

    private void SetMaterial(GameObject target, Material material)
    {
        if (material != null)
            target.GetComponent<Renderer>().sharedMaterial = material;
    }
}
