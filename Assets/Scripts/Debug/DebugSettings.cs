using UnityEngine;

public class DebugSettings : MonoBehaviour
{
    public static DebugSettings Instance;

    [Header("Global")]
    public bool debugEnabled = true;

    [Header("Creatures")]
    public bool showCreatureTargets = true;
    public bool showHungerBars = true;
    public bool showSpeciesColor = true;
    public bool showGenomeInfo = true;

    [Header("Food")]
    public bool showFoodRadius = false;

    private void Awake()
    {
        Instance = this;
    }
}
