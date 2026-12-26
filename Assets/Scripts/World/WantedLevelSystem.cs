using UnityEngine;
using UnityEngine.Events;

public class WantedLevelSystem : MonoBehaviour
{
    [Range(0, 5)] public int wantedLevel;
    public UnityEvent<int> onWantedLevelChanged;
    public Transform player;
    public GameObject policeVehiclePrefab;
    public Transform[] policeSpawnPoints;
    public float spawnInterval = 20f;
    private float timer;

    private void Update()
    {
        if (wantedLevel <= 0 || policeVehiclePrefab == null || policeSpawnPoints == null || policeSpawnPoints.Length == 0) return;
        timer += Time.deltaTime;
        if (timer >= spawnInterval) { timer = 0f; SpawnPoliceVehicle(); }
    }

    public void IncreaseWantedLevel() => SetWantedLevel(wantedLevel + 1);
    public void ClearWantedLevel() => SetWantedLevel(0);
    public void SetWantedLevel(int level)
    {
        int next = Mathf.Clamp(level, 0, 5);
        if (next == wantedLevel) return;
        wantedLevel = next;
        onWantedLevelChanged?.Invoke(wantedLevel);
    }

    private void SpawnPoliceVehicle()
    {
        Transform point = policeSpawnPoints[Random.Range(0, policeSpawnPoints.Length)];
        Instantiate(policeVehiclePrefab, point.position, point.rotation);
    }
}