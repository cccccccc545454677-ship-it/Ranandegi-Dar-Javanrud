using UnityEngine;

/// <summary>
/// Builds configurable placeholder access roads and village markers around Javanrud.
/// Enter verified map positions in the Inspector. This script does not contain
/// surveyed village coordinates or download map data; use JavanrudOsmImporter
/// with an OpenStreetMap export for real road geometry.
/// </summary>
public class JavanrudNearbyVillages : MonoBehaviour
{
    [System.Serializable]
    public class VillageRoute
    {
        public string villageName = "Village";
        public Vector3 cityConnectionPoint;
        public Vector3 villageCentre;
        [Min(3f)] public float roadWidth = 6f;
        [Min(0.1f)] public float roadThickness = 0.16f;
        [Min(5f)] public float markerRadius = 12f;
        [Min(0.1f)] public float markerHeight = 0.25f;
    }

    [Header("Add verified route endpoints from the real map")]
    public VillageRoute[] routes;

    [Header("Optional materials")]
    public Material roadMaterial;
    public Material villageMarkerMaterial;

    [ContextMenu("Build Nearby Village Routes")]
    public void BuildRoutes()
    {
        Transform previous = transform.Find("GeneratedVillageRoutes");
        if (previous != null) DestroyImmediate(previous.gameObject);

        GameObject container = new GameObject("GeneratedVillageRoutes");
        Transform root = container.transform;
        root.SetParent(transform, false);

        int built = 0;
        if (routes != null)
        {
            foreach (VillageRoute route in routes)
            {
                if (route == null || string.IsNullOrWhiteSpace(route.villageName))
                    continue;

                Vector3 delta = route.villageCentre - route.cityConnectionPoint;
                delta.y = 0f;
                if (delta.sqrMagnitude < 1f)
                    continue;

                GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
                road.name = route.villageName + "_Access_Road";
                road.transform.SetParent(root, false);
                road.transform.position = (route.cityConnectionPoint + route.villageCentre) * 0.5f;
                road.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
                road.transform.localScale = new Vector3(
                    route.roadWidth,
                    route.roadThickness,
                    delta.magnitude);
                ApplyMaterial(road, roadMaterial);

                GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                marker.name = route.villageName + "_Location_Marker";
                marker.transform.SetParent(root, false);
                marker.transform.position = route.villageCentre + Vector3.up * (route.markerHeight * 0.5f);
                marker.transform.localScale = new Vector3(
                    route.markerRadius * 2f,
                    route.markerHeight * 0.5f,
                    route.markerRadius * 2f);
                ApplyMaterial(marker, villageMarkerMaterial);

                built++;
            }
        }

        Debug.Log("Built " + built + " configurable village access route(s). Replace markers with detailed village terrain, roads and buildings using verified map data.");
    }

    private void ApplyMaterial(GameObject target, Material material)
    {
        if (material != null)
            target.GetComponent<Renderer>().sharedMaterial = material;
    }
}
