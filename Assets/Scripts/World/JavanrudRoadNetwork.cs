using UnityEngine;

/// <summary>
/// Creates simple placeholder road strips at runtime. Replace these with surveyed
/// Javanrud road meshes, sidewalks, buildings and terrain before release.
/// </summary>
public class JavanrudRoadNetwork : MonoBehaviour
{
    public Material roadMaterial;
    public float roadWidth = 8f;
    public float roadThickness = 0.2f;
    public Vector3[] roadPoints;

    [ContextMenu("Build Placeholder Roads")]
    public void BuildPlaceholderRoads()
    {
        if (roadPoints == null || roadPoints.Length < 2) return;
        Transform root = transform.Find("GeneratedRoads");
        if (root == null) { GameObject holder = new GameObject("GeneratedRoads"); root = holder.transform; root.SetParent(transform, false); }
        for (int i = root.childCount - 1; i >= 0; i--) DestroyImmediate(root.GetChild(i).gameObject);

        for (int i = 0; i < roadPoints.Length - 1; i++)
        {
            Vector3 a = roadPoints[i], b = roadPoints[i + 1];
            Vector3 delta = b - a;
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "RoadSegment_" + i;
            road.transform.SetParent(root, false);
            road.transform.position = (a + b) * 0.5f;
            road.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
            road.transform.localScale = new Vector3(roadWidth, roadThickness, delta.magnitude);
            if (roadMaterial != null) road.GetComponent<Renderer>().sharedMaterial = roadMaterial;
        }
    }
}