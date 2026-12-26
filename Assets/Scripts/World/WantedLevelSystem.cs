using UnityEngine;
using UnityEngine.Events;

/// <summary>Police and wanted-level gameplay is disabled for this project.</summary>
public class WantedLevelSystem : MonoBehaviour
{
    public UnityEvent<int> onWantedLevelChanged;
    public int wantedLevel => 0;

    private void Awake()
    {
        enabled = false;
        onWantedLevelChanged?.Invoke(0);
    }

    public void IncreaseWantedLevel() { }
    public void ClearWantedLevel() { onWantedLevelChanged?.Invoke(0); }
    public void SetWantedLevel(int level) { onWantedLevelChanged?.Invoke(0); }
}