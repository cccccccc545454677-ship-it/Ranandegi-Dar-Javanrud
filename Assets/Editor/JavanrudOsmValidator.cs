#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Checks an OSM XML extract before importing it. It does not download map data.
/// Expected file: Assets/StreamingAssets/javanrud.osm
/// </summary>
public static class JavanrudOsmValidator
{
    private const double CenterLat = 34.8085;
    private const double CenterLon = 46.4931;

    [MenuItem("Javanrud/Validate OSM Map File")]
    public static void Validate()
    {
        string file = System.IO.Path.Combine(Application.dataPath, "StreamingAssets/javanrud.osm");
        if (!System.IO.File.Exists(file))
        {
            EditorUtility.DisplayDialog("بررسی نقشه جوانرود",
                "فایل نقشه پیدا نشد. ابتدا فایل OSM منطقه جوانرود را با نام javanrud.osm در مسیر Assets/StreamingAssets قرار بده.",
                "باشه");
            return;
        }

        try
        {
            XmlDocument doc = new XmlDocument();
            doc.Load(file);
            XmlNodeList nodeList = doc.SelectNodes("/osm/node");
            XmlNodeList wayList = doc.SelectNodes("/osm/way");
            if (nodeList == null || wayList == null)
                throw new Exception("ساختار فایل، OSM XML معتبر نیست.");

            var knownNodes = new HashSet<string>();
            int insideNodes = 0;
            double minLat = double.MaxValue, maxLat = double.MinValue;
            double minLon = double.MaxValue, maxLon = double.MinValue;

            foreach (XmlNode node in nodeList)
            {
                string id = node.Attributes["id"].Value;
                double lat = double.Parse(node.Attributes["lat"].Value, CultureInfo.InvariantCulture);
                double lon = double.Parse(node.Attributes["lon"].Value, CultureInfo.InvariantCulture);
                knownNodes.Add(id);
                minLat = Math.Min(minLat, lat); maxLat = Math.Max(maxLat, lat);
                minLon = Math.Min(minLon, lon); maxLon = Math.Max(maxLon, lon);
                if (Math.Abs(lat - CenterLat) <= 0.12 && Math.Abs(lon - CenterLon) <= 0.12)
                    insideNodes++;
            }

            int roads = 0, buildings = 0, missingRefs = 0;
            foreach (XmlNode way in wayList)
            {
                if (way.SelectSingleNode("tag[@k='highway']") != null) roads++;
                if (way.SelectSingleNode("tag[@k='building']") != null) buildings++;
                foreach (XmlNode nd in way.SelectNodes("nd"))
                    if (!knownNodes.Contains(nd.Attributes["ref"].Value)) missingRefs++;
            }

            bool nearJavanrud = nodeList.Count > 0 &&
                Math.Abs((minLat + maxLat) * 0.5 - CenterLat) < 0.12 &&
                Math.Abs((minLon + maxLon) * 0.5 - CenterLon) < 0.12;

            string report =
                "تعداد نقاط: " + nodeList.Count +
                "\nتعداد مسیرها: " + wayList.Count +
                "\nراه‌های دارای برچسب highway: " + roads +
                "\nساختمان‌های دارای برچسب building: " + buildings +
                "\nنقاط نزدیک محدوده جوانرود: " + insideNodes +
                "\nارجاع‌های ناقص به نقاط: " + missingRefs +
                "\nمحدوده فایل نزدیک جوانرود: " + (nearJavanrud ? "بله" : "خیر") +
                "\n\nمنبع نقشه باید با ذکر © OpenStreetMap contributors منتشر شود.";

            Debug.Log("Javanrud OSM validation\n" + report);
            EditorUtility.DisplayDialog("گزارش بررسی نقشه", report, "باشه");
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            EditorUtility.DisplayDialog("خطا در بررسی نقشه",
                "فایل خوانده نشد یا XML معتبر نیست. جزئیات در Console آمده است.\n" + ex.Message,
                "باشه");
        }
    }
}
#endif
