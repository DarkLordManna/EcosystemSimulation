using UnityEngine;

public class SpatialDebugSettings : MonoBehaviour
{
    public static SpatialDebugSettings Instance;

    [Header("Master")]
    public bool debugEnabledSpatial = true;


    [Header("Grid")]
    public bool showGrid = true;

    [Header("Heatmaps")]
    public bool showCreatureDensity = true;
    public bool showPredatorPressure = true;
    public bool showFoodDensity = false;

    [Header("Appearance")]
    public float heatmapHeight = 0.05f;
    public float maxDensity = 10f;

    private void Awake()
    {
        Instance = this;
    }
}
