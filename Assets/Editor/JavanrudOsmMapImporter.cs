#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Imports OpenStreetMap XML for the Javanrud area as simple Unity road and
/// building geometry. This is an editor utility, not a finished 3D city.
/// Download an OSM XML extract and place it at:
/// Assets/StreamingAssets/javanrud.osm
/// </summary>
public static class JavanrudOsmMapImporter
{
    private const double OriginLat = 34.8085;
    private const double OriginLon = 46.4931;
    private const double EarthRadius = 6378137.0;
    private const float RoadWidth = 6f;
    private const float BuildingHeight = 7f;

    private sealed class OsmNode
    {
        public double lat, lon;
    }

    [MenuItem("Javanrud/Import OSM XML Map")]
    public static void ImportMap()
    {
        string file = System.IO.Path.Combine(Application.dataPath, "StreamingAssets/javanrud.osm");
        if (!System.IO.File.Exists(file))
        {
            EditorUtility.DisplayDialog("Javanrud map",
                "فایل نقشه پیدا نشد. فایل OSM با نام javanrud.osm را در پوشه Assets/StreamingAssets قرار بده.",
                "باشه");
            return;
        }

        var nodes = new Dictionary<string, OsmNode>();
        var ways = new List<XmlElement>();
        var doc = new XmlDocument();
        doc.Load(file);

        foreach (XmlNode n in doc.SelectNodes("/osm/node"))
        {
            nodes[n.Attributes["id"].Value] = new OsmNode {
                lat = double.Parse(n.Attributes["lat"].Value, CultureInfo.InvariantCulture),
                lon = double.Parse(n.Attributes["lon"].Value, CultureInfo.InvariantCulture)
            };
        }
        foreach (XmlNode w in doc.SelectNodes("/osm/way"))
            ways.Add((XmlElement)w);

        Transform old = GameObject.Find("ImportedJavanrudOSM")?.transform;
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        GameObject rootObject = new GameObject("ImportedJavanrudOSM");
        Undo.RegisterCreatedObjectUndo(rootObject, "Import Javanrud OSM");
        Transform root = rootObject.transform;

        int roadCount = 0, buildingCount = 0;
        foreach (XmlElement way in ways)
        {
            bool isRoad = way.SelectSingleNode("tag[@k='highway']") != null;
            bool isBuilding = way.SelectSingleNode("tag[@k='building']") != null;
            if (!isRoad && !isBuilding) continue;

            var points = new List<Vector3>();
            foreach (XmlNode nd in way.SelectNodes("nd"))
            {
                string id = nd.Attributes["ref"].Value;
                if (!nodes.TryGetValue(id, out OsmNode node)) continue;
                points.Add(ToUnity(node.lat, node.lon));
            }
            if (points.Count < 2) continue;

            if (isRoad)
            {
                for (int i = 0; i < points.Count - 1; i++)
                {
                    Vector3 a = points[i], b = points[i + 1];
                    Vector3 delta = b - a;
                    if (delta.sqrMagnitude < 0.01f) continue;
                    var segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    segment.name = "OSM_Road_" + (++roadCount);
                    segment.transform.SetParent(root, false);
                    segment.transform.position = (a + b) * 0.5f;
                    segment.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
                    segment.transform.localScale = new Vector3(RoadWidth, 0.12f, delta.magnitude);
                }
            }
            else if (isBuilding && points.Count >= 4)
            {
                Vector3 min = points[0], max = points[0];
                foreach (Vector3 p in points) { min = Vector3.Min(min, p); max = Vector3.Max(max, p); }
                Vector3 size = max - min;
                if (size.x < 1f || size.z < 1f) continue;
                var building = GameObject.CreatePrimitive(PrimitiveType.Cube);
                building.name = "OSM_Building_" + (++buildingCount);
                building.transform.SetParent(root, false);
                building.transform.position = new Vector3((min.x + max.x) * .5f,
                    BuildingHeight * .5f, (min.z + max.z) * .5f);
                building.transform.localScale = new Vector3(size.x, BuildingHeight, size.z);
            }
        }

        EditorUtility.SetDirty(rootObject);
        Debug.Log("Javanrud OSM import finished. Roads: " + roadCount + ", approximate buildings: " + buildingCount);
        EditorUtility.DisplayDialog("Javanrud map imported",
            "راه‌ها: " + roadCount + "\nساختمان‌های تقریبی: " + buildingCount +
            "\nاین هندسه اولیه است؛ برای نسخه نهایی باید اصلاح و بهینه‌سازی شود.", "باشه");
    }

    private static Vector3 ToUnity(double lat, double lon)
    {
        double x = (lon - OriginLon) * Math.PI / 180.0 * EarthRadius *
                   Math.Cos(OriginLat * Math.PI / 180.0);
        double z = (lat - OriginLat) * Math.PI / 180.0 * EarthRadius;
        return new Vector3((float)x, 0f, (float)z);
    }
}
#endif
