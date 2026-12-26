using UnityEngine;

/// <summary>
/// Geographic reference and coordinate conversion for the real Javanrud map.
/// Road/building geometry must be imported from OpenStreetMap (ODbL) data;
/// this component does not invent or generate the city's actual street layout.
/// </summary>
public class JavanrudMapSettings : MonoBehaviour
{
    [Header("Javanrud city centre (WGS84)")]
    public double latitude = 34.8085;
    public double longitude = 46.4931;

    [Header("Map scope")]
    public bool includeRealCityStreets = true;
    public bool includeAlleysAndNeighbourhoods = true;
    public bool includeResidentialBuildings = true;
    public bool includeSquaresAndCityEntrances = true;
    public bool includeSurroundingRoads = true;
    public bool includeNearbyVillages = true;

    [Header("Unity map scale")]
    [Tooltip("Approximate Unity metres per real-world metre. Keep 1 for 1:1 scale.")]
    public float scale = 1f;

    private const double EarthRadiusMetres = 6378137.0;

    /// <summary>Converts WGS84 latitude/longitude into Unity X/Z metres relative to Javanrud.</summary>
    public Vector3 GeoToUnity(double lat, double lon)
    {
        double lat0 = latitude * Mathf.Deg2Rad;
        double north = (lat - latitude) * Mathf.Deg2Rad * EarthRadiusMetres;
        double east = (lon - longitude) * Mathf.Deg2Rad * EarthRadiusMetres * System.Math.Cos(lat0);
        return new Vector3((float)east * scale, 0f, (float)north * scale);
    }

    /// <summary>Returns the OpenStreetMap attribution required for imported map data.</summary>
    public string GetMapAttribution()
    {
        return "© OpenStreetMap contributors — https://www.openstreetmap.org/copyright";
    }
}
