using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

/// <summary>
/// Imports real road and building footprints from an OpenStreetMap .osm XML export.
/// Put the exported file at Assets/StreamingAssets/Javanrud.osm.
/// OSM data is © OpenStreetMap contributors and is licensed under ODbL.
/// This creates simple geometry; it is not a finished photorealistic city.
/// </summary>
public class JavanrudOsmImporter : MonoBehaviour
{
    [Header("Input")]
    public string osmFileName = "Javanrud.osm";
    public double originLatitude = 34.8085;
    public double originLongitude = 46.4931;

    [Header("Generation")]
    public float metresToUnity = 1f;
    public float roadWidth = 5f;
    public float roadThickness = 0.12f;
    public float buildingHeight = 5f;
    public Material roadMaterial;
    public Material buildingMaterial;

    private const double EarthRadius = 6378137.0;

    [ContextMenu("Import Javanrud OSM")]
    public void ImportOsm()
    {
        string path = Path.Combine(Application.streamingAssetsPath, osmFileName);
        if (!File.Exists(path))
        {
            Debug.LogError("OSM file not found: " + path + ". Export Javanrud data as .osm XML and place it in StreamingAssets.");
            return;
        }

        XmlDocument doc = new XmlDocument();
        doc.Load(path);
        Dictionary<long, Vector3> nodes = new Dictionary<long, Vector3>();
        XmlNodeList nodeList = doc.SelectNodes("/osm/node");
        foreach (XmlNode n in nodeList)
        {
            long id = long.Parse(n.Attributes["id"].Value);
            double lat = double.Parse(n.Attributes["lat"].Value, System.Globalization.CultureInfo.InvariantCulture);
            double lon = double.Parse(n.Attributes["lon"].Value, System.Globalization.CultureInfo.InvariantCulture);
            nodes[id] = GeoToUnity(lat, lon);
        }

        Transform root = transform.Find("GeneratedOSM");
        if (root != null) DestroyImmediate(root.gameObject);
        GameObject holder = new GameObject("GeneratedOSM");
        root = holder.transform;
        root.SetParent(transform, false);

        int roads = 0, buildings = 0;
        XmlNodeList ways = doc.SelectNodes("/osm/way");
        foreach (XmlNode way in ways)
        {
            bool isRoad = false, isBuilding = false;
            XmlNodeList tags = way.SelectNodes("tag");
            foreach (XmlNode tag in tags)
            {
                string key = tag.Attributes["k"].Value;
                string value = tag.Attributes["v"].Value;
                if (key == "highway" && value != "footway" && value != "path" && value != "steps")
                    isRoad = true;
                if (key == "building" && value != "no") isBuilding = true;
            }

            List<Vector3> points = new List<Vector3>();
            XmlNodeList refs = way.SelectNodes("nd");
            foreach (XmlNode nd in refs)
            {
                long id = long.Parse(nd.Attributes["ref"].Value);
                if (nodes.TryGetValue(id, out Vector3 p)) points.Add(p);
            }

            if (isRoad && points.Count >= 2)
            {
                for (int i = 0; i < points.Count - 1; i++)
                    CreateRoadSegment(root, points[i], points[i + 1], roads++);
            }
            else if (isBuilding && points.Count >= 4)
            {
                CreateBuildingFootprint(root, points, buildings++);
            }
        }

        Debug.Log("OSM import complete. Road segments: " + roads + ", building footprints: " + buildings);
    }

    private Vector3 GeoToUnity(double lat, double lon)
    {
        double lat0 = originLatitude * Math.PI / 180.0;
        double north = (lat - originLatitude) * Math.PI / 180.0 * EarthRadius;
        double east = (lon - originLongitude) * Math.PI / 180.0 * EarthRadius * Math.Cos(lat0);
        return new Vector3((float)east * metresToUnity, 0f, (float)north * metresToUnity);
    }

    private void CreateRoadSegment(Transform root, Vector3 a, Vector3 b, int index)
    {
        Vector3 delta = b - a;
        if (delta.sqrMagnitude < 0.01f) return;
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "OSM_Road_" + index;
        road.transform.SetParent(root, false);
        road.transform.localPosition = (a + b) * 0.5f;
        road.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        road.transform.localScale = new Vector3(roadWidth, roadThickness, delta.magnitude);
        if (roadMaterial != null) road.GetComponent<Renderer>().sharedMaterial = roadMaterial;
    }

    private void CreateBuildingFootprint(Transform root, List<Vector3> points, int index)
    {
        Vector3 min = points[0], max = points[0], centre = Vector3.zero;
        foreach (Vector3 p in points) { centre += p; min = Vector3.Min(min, p); max = Vector3.Max(max, p); }
        centre /= points.Count;
        float width = Mathf.Max(2f, max.x - min.x);
        float depth = Mathf.Max(2f, max.z - min.z);
        GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
        building.name = "OSM_Building_" + index;
        building.transform.SetParent(root, false);
        building.transform.localPosition = centre + Vector3.up * (buildingHeight * 0.5f);
        building.transform.localScale = new Vector3(width, buildingHeight, depth);
        if (buildingMaterial != null) building.GetComponent<Renderer>().sharedMaterial = buildingMaterial;
    }
}
