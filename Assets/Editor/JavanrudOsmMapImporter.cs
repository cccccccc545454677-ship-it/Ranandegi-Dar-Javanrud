#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Imports OSM roads, approximate building footprints, place labels and service/parking POIs.
/// Geometry is a lightweight prototype representation, not a photorealistic city model.
/// </summary>
public static class JavanrudOsmMapImporter
{
    private const double OriginLat = 34.8085;
    private const double OriginLon = 46.4931;
    private const double EarthRadius = 6378137.0;
    private const float BuildingHeight = 7f;

    private sealed class OsmNode
    {
        public double lat, lon;
        public readonly Dictionary<string, string> tags = new Dictionary<string, string>();
    }

    private sealed class OsmWay
    {
        public string id;
        public readonly List<string> refs = new List<string>();
        public readonly Dictionary<string, string> tags = new Dictionary<string, string>();
    }

    [MenuItem("Javanrud/Import OSM XML Map")]
    public static void ImportMap()
    {
        string file = System.IO.Path.Combine(Application.dataPath, "StreamingAssets/javanrud.osm");
        if (!System.IO.File.Exists(file))
        {
            EditorUtility.DisplayDialog("Javanrud map",
                "فایل نقشه پیدا نشد. ابتدا Javanrud > Download Real OSM Data را اجرا کن.", "باشه");
            return;
        }

        try
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(file);
            var nodes = new Dictionary<string, OsmNode>();
            var ways = new List<OsmWay>();

            foreach (XmlNode element in doc.SelectNodes("/osm/node"))
            {
                string id = element.Attributes["id"].Value;
                var node = new OsmNode {
                    lat = Parse(element.Attributes["lat"].Value),
                    lon = Parse(element.Attributes["lon"].Value)
                };
                ReadTags(element, node.tags);
                nodes[id] = node;
            }

            foreach (XmlNode element in doc.SelectNodes("/osm/way"))
            {
                var way = new OsmWay { id = element.Attributes["id"].Value };
                foreach (XmlNode nd in element.SelectNodes("nd"))
                    way.refs.Add(nd.Attributes["ref"].Value);
                ReadTags(element, way.tags);
                ways.Add(way);
            }

            Transform previous = GameObject.Find("ImportedJavanrudOSM")?.transform;
            if (previous != null) Undo.DestroyObjectImmediate(previous.gameObject);
            RemovePrototypeBlockout();
            GameObject rootObject = new GameObject("ImportedJavanrudOSM");
            Undo.RegisterCreatedObjectUndo(rootObject, "Import Javanrud OSM");
            Transform root = rootObject.transform;

            Material roadMaterial = MakeMaterial("OSM_Road_Material", new Color(.17f,.18f,.19f));
            Material buildingMaterial = MakeMaterial("OSM_Building_Material", new Color(.62f,.59f,.53f));
            Material villageMaterial = MakeMaterial("OSM_Village_Material", new Color(.18f,.48f,.22f));
            Material serviceMaterial = MakeMaterial("OSM_Service_Material", new Color(.9f,.55f,.08f));
            Material terrainMaterial = MakeMaterial("OSM_Terrain_Material", new Color(.25f,.34f,.22f));
            GameObject terrain = GameObject.CreatePrimitive(PrimitiveType.Plane);
            terrain.name = "Javanrud_OSM_Terrain_Base";
            terrain.transform.SetParent(root, false);
            terrain.transform.position = new Vector3(0f, -.12f, 0f);
            terrain.transform.localScale = new Vector3(3000f, 1f, 3000f);
            terrain.GetComponent<Renderer>().sharedMaterial = terrainMaterial;
            GameObjectUtility.SetStaticEditorFlags(terrain, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);

            int roads = 0, buildings = 0, villages = 0, fuel = 0, repair = 0, parking = 0;
            foreach (OsmWay way in ways)
            {
                var points = ResolvePoints(way, nodes);
                if (points.Count < 1) continue;
                string highway;
                if (way.tags.TryGetValue("highway", out highway) && points.Count > 1)
                {
                    float width = RoadWidth(highway);
                    for (int i = 0; i < points.Count - 1; i++)
                    {
                        Vector3 a = points[i], b = points[i + 1];
                        if ((b - a).sqrMagnitude < .01f) continue;
                        int laneCount;
                        string oneWay;
                        bool dividedBoulevard = way.tags.TryGetValue("lanes", out string laneText) &&
                            int.TryParse(laneText, out laneCount) && laneCount >= 4 &&
                            (!way.tags.TryGetValue("oneway", out oneWay) || oneWay != "yes");
                        if (dividedBoulevard)
                            CreateDividedBoulevardSegment(root, a, b, width, roadMaterial, ++roads);
                        else
                            CreateRoadSegment(root, a, b, width, roadMaterial, "OSM_Road_" + highway + "_" + (++roads));
                    }
                }

                if (way.tags.ContainsKey("building") && points.Count >= 4)
                {
                    CreateBuilding(root, points, buildingMaterial, ++buildings);
                }

                if (IsRoundabout(way.tags) && points.Count >= 4)
                    CreateRoundabout(root, points, roadMaterial, roads + 1);

                Vector3 centre = Average(points);
                if (IsVillage(way.tags))
                {
                    CreateVillageMarker(root, centre, GetName(way.tags, "روستا"), villageMaterial);
                    villages++;
                }
                CreateAmenity(root, way.tags, centre, serviceMaterial, ref fuel, ref repair, ref parking);
            }

            foreach (KeyValuePair<string, OsmNode> pair in nodes)
            {
                Vector3 point = ToUnity(pair.Value.lat, pair.Value.lon);
                if (IsVillage(pair.Value.tags))
                {
                    CreateVillageMarker(root, point, GetName(pair.Value.tags, "آبادی"), villageMaterial);
                    villages++;
                }
                CreateAmenity(root, pair.Value.tags, point, serviceMaterial, ref fuel, ref repair, ref parking);
            }

            EditorUtility.SetDirty(rootObject);
            AssetDatabase.SaveAssets();
            Debug.Log("Javanrud OSM import: roads=" + roads + ", approximate buildings=" + buildings +
                ", village labels=" + villages + ", fuel=" + fuel + ", repair=" + repair + ", parking=" + parking);
            EditorUtility.DisplayDialog("نقشه جوانرود وارد شد",
                "راه‌ها: " + roads + "\nساختمان‌های تقریبی: " + buildings +
                "\nنشان روستاها: " + villages + "\nپمپ‌بنزین‌های OSM: " + fuel +
                "\nتعمیرگاه‌های OSM: " + repair + "\nپارکینگ‌های OSM: " + parking +
                "\n\nاین هندسه سبک و تقریبی است؛ اطلاعات OSM ممکن است ناقص باشد.\n© OpenStreetMap contributors",
                "باشه");
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            EditorUtility.DisplayDialog("خطا در واردکردن نقشه", ex.Message, "باشه");
        }
    }

    private static void ReadTags(XmlNode element, Dictionary<string,string> tags)
    {
        foreach (XmlNode tag in element.SelectNodes("tag"))
        {
            string key = tag.Attributes["k"].Value;
            string value = tag.Attributes["v"].Value;
            tags[key] = value;
        }
    }

    private static List<Vector3> ResolvePoints(OsmWay way, Dictionary<string,OsmNode> nodes)
    {
        var points = new List<Vector3>();
        foreach (string id in way.refs)
        {
            OsmNode node;
            if (nodes.TryGetValue(id, out node)) points.Add(ToUnity(node.lat, node.lon));
        }
        return points;
    }

    private static void RemovePrototypeBlockout()
    {
        GameObject[] all = Resources.FindObjectsOfTypeAll<GameObject>();
        foreach (GameObject item in all)
        {
            if (item == null || !item.scene.IsValid()) continue;
            if (item.name.StartsWith("PrototypeRoad_") || item.name.StartsWith("BlockoutBuilding_") ||
                item.name == "PrototypeGround_NOT_REAL_MAP")
                Undo.DestroyObjectImmediate(item);
        }
    }

    private static bool IsRoundabout(Dictionary<string,string> tags)
    {
        string junction;
        return tags.TryGetValue("junction", out junction) && junction == "roundabout";
    }

    private static void CreateRoundabout(Transform root, List<Vector3> points, Material material, int index)
    {
        Vector3 centre = Average(points);
        float radius = 0f;
        foreach (Vector3 point in points) radius += Vector3.Distance(centre, point);
        radius /= points.Count;
        if (radius < 4f || radius > 80f) return;
        const int segments = 32;
        for (int i = 0; i < segments; i++)
        {
            float a0 = i * Mathf.PI * 2f / segments;
            float a1 = (i + 1) * Mathf.PI * 2f / segments;
            Vector3 a = centre + new Vector3(Mathf.Cos(a0) * radius, .05f, Mathf.Sin(a0) * radius);
            Vector3 b = centre + new Vector3(Mathf.Cos(a1) * radius, .05f, Mathf.Sin(a1) * radius);
            GameObject strip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            strip.name = "OSM_Roundabout_" + index + "_" + i;
            strip.transform.SetParent(root, false);
            strip.transform.position = (a + b) * .5f;
            strip.transform.rotation = Quaternion.LookRotation((b - a).normalized, Vector3.up);
            strip.transform.localScale = new Vector3(6f,.12f,Vector3.Distance(a,b) + .4f);
            strip.GetComponent<Renderer>().sharedMaterial = material;
        }
    }

    private static void CreateRoadSegment(Transform root, Vector3 a, Vector3 b, float width,
        Material material, string objectName)
    {
        Vector3 delta = b - a;
        if (delta.sqrMagnitude < .01f) return;
        GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        segment.name = objectName;
        segment.transform.SetParent(root, false);
        segment.transform.position = (a + b) * .5f + Vector3.up * .03f;
        segment.transform.rotation = Quaternion.LookRotation(delta.normalized, Vector3.up);
        segment.transform.localScale = new Vector3(width, .12f, delta.magnitude);
        segment.GetComponent<Renderer>().sharedMaterial = material;
        GameObjectUtility.SetStaticEditorFlags(segment,
            StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }

    private static void CreateDividedBoulevardSegment(Transform root, Vector3 a, Vector3 b,
        float totalWidth, Material material, int index)
    {
        Vector3 delta = b - a;
        delta.y = 0f;
        if (delta.sqrMagnitude < .01f) return;
        Vector3 direction = delta.normalized;
        Vector3 side = Vector3.Cross(Vector3.up, direction).normalized;
        const float medianWidth = 1.4f;
        float carriagewayWidth = Mathf.Max(2f, (totalWidth - medianWidth) * .5f);
        Vector3 centre = (a + b) * .5f;
        float offset = medianWidth * .5f + carriagewayWidth * .5f;
        CreateRoadSegment(root, a - side * offset, b - side * offset,
            carriagewayWidth, material, "OSM_Boulevard_Left_" + index);
        CreateRoadSegment(root, a + side * offset, b + side * offset,
            carriagewayWidth, material, "OSM_Boulevard_Right_" + index);

        GameObject median = GameObject.CreatePrimitive(PrimitiveType.Cube);
        median.name = "OSM_Boulevard_Median_" + index;
        median.transform.SetParent(root, false);
        median.transform.position = centre + Vector3.up * .16f;
        median.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        median.transform.localScale = new Vector3(medianWidth, .3f, delta.magnitude);
        median.GetComponent<Renderer>().sharedMaterial = material;
        GameObjectUtility.SetStaticEditorFlags(median,
            StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }

    private static void CreateBuilding(Transform root, List<Vector3> points, Material material, int index)
    {
        Vector3 min = points[0], max = points[0];
        foreach (Vector3 point in points) { min = Vector3.Min(min, point); max = Vector3.Max(max, point); }
        Vector3 size = max - min;
        if (size.x < 1f || size.z < 1f) return;
        GameObject building = GameObject.CreatePrimitive(PrimitiveType.Cube);
        building.name = "OSM_Building_Approx_" + index;
        building.transform.SetParent(root, false);
        building.transform.position = new Vector3((min.x + max.x) * .5f, BuildingHeight * .5f, (min.z + max.z) * .5f);
        building.transform.localScale = new Vector3(size.x, BuildingHeight, size.z);
        building.GetComponent<Renderer>().sharedMaterial = material;
        GameObjectUtility.SetStaticEditorFlags(building,
            StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic);
    }

    private static void CreateVillageMarker(Transform root, Vector3 point, string label, Material material)
    {
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "OSM_Village_" + label;
        marker.transform.SetParent(root, false);
        marker.transform.position = point + Vector3.up * .35f;
        marker.transform.localScale = new Vector3(7f,.7f,7f);
        marker.GetComponent<Renderer>().sharedMaterial = material;
        GameObject textObject = new GameObject("VillageLabel_" + label);
        textObject.transform.SetParent(root, false);
        textObject.transform.position = point + Vector3.up * 3f;
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = label;
        text.characterSize = 1.8f;
        text.fontSize = 48;
        text.anchor = TextAnchor.MiddleCenter;
        text.color = Color.white;
    }

    private static void CreateAmenity(Transform root, Dictionary<string,string> tags, Vector3 point,
        Material material, ref int fuel, ref int repair, ref int parking)
    {
        string amenity;
        tags.TryGetValue("amenity", out amenity);
        string shop;
        tags.TryGetValue("shop", out shop);
        bool isFuel = amenity == "fuel";
        bool isRepair = amenity == "car_repair" || shop == "car_repair";
        bool isParking = amenity == "parking";
        if (!isFuel && !isRepair && !isParking) return;

        string label = GetName(tags, isFuel ? "پمپ بنزین" : isRepair ? "تعمیرگاه" : "پارکینگ");
        GameObject poi = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        poi.name = "OSM_" + amenity + "_" + label;
        poi.transform.SetParent(root, false);
        poi.transform.position = point + Vector3.up * .45f;
        poi.transform.localScale = new Vector3(5f,.9f,5f);
        poi.GetComponent<Renderer>().sharedMaterial = material;

        GameObject trigger = new GameObject(label + "_Trigger");
        trigger.transform.SetParent(root, false);
        trigger.transform.position = point + Vector3.up;
        BoxCollider box = trigger.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(12f,4f,12f);

        if (isParking)
        {
            trigger.AddComponent<ParkingZone>();
            parking++;
        }
        else
        {
            VehicleServicePoint service = trigger.AddComponent<VehicleServicePoint>();
            service.repairPrice = 0;
            service.fuelPrice = 0;
            if (isFuel) fuel++;
            if (isRepair) repair++;
        }

        GameObject textObject = new GameObject("POILabel_" + label);
        textObject.transform.SetParent(root, false);
        textObject.transform.position = point + Vector3.up * 4f;
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = label;
        text.characterSize = 1.5f;
        text.fontSize = 40;
        text.anchor = TextAnchor.MiddleCenter;
        text.color = Color.white;
    }

    private static bool IsVillage(Dictionary<string,string> tags)
    {
        string place;
        return tags.TryGetValue("place", out place) &&
            (place == "village" || place == "hamlet" || place == "town");
    }

    private static string GetName(Dictionary<string,string> tags, string fallback)
    {
        string name;
        if (tags.TryGetValue("name:fa", out name) && !string.IsNullOrEmpty(name)) return name;
        if (tags.TryGetValue("name", out name) && !string.IsNullOrEmpty(name)) return name;
        return fallback;
    }

    private static float RoadWidth(string type)
    {
        switch (type)
        {
            case "motorway": case "motorway_link": return 14f;
            case "trunk": case "trunk_link": return 12f;
            case "primary": case "primary_link": return 10f;
            case "secondary": case "secondary_link": return 8f;
            case "tertiary": case "tertiary_link": return 7f;
            case "residential": return 5.5f;
            case "living_street": return 5f;
            case "service": return 4f;
            case "track": return 3.5f;
            case "footway": case "path": return 1.5f;
            default: return 5f;
        }
    }

    private static Vector3 Average(List<Vector3> points)
    {
        Vector3 sum = Vector3.zero;
        foreach (Vector3 point in points) sum += point;
        return sum / points.Count;
    }

    private static double Parse(string value)
    {
        return double.Parse(value, CultureInfo.InvariantCulture);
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

    private static Vector3 ToUnity(double lat, double lon)
    {
        double x = (lon - OriginLon) * Math.PI / 180.0 * EarthRadius *
                   Math.Cos(OriginLat * Math.PI / 180.0);
        double z = (lat - OriginLat) * Math.PI / 180.0 * EarthRadius;
        return new Vector3((float)x, 0f, (float)z);
    }
}
#endif
