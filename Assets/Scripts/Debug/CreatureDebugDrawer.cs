using UnityEngine;

[RequireComponent(typeof(Creature))]
public class CreatureDebugDrawer : MonoBehaviour
{
    private Creature creature;
    private WanderAI ai;

    private void Awake()
    {
        creature = GetComponent<Creature>();
        ai = GetComponent<WanderAI>();
    }

    private void OnDrawGizmos()
    {
        if (DebugSettings.Instance == null) return;
        if (!DebugSettings.Instance.debugEnabled) return;

        DrawSpeciesColor();
        DrawTarget();
        DrawHungerBar();
        DrawGenomeInfo();
    }

    private void DrawSpeciesColor()
    {
        if (!DebugSettings.Instance.showSpeciesColor) return;

        Gizmos.color = creature.species == SpeciesType.Predator
            ? Color.red
            : Color.green;

        Gizmos.DrawWireSphere(transform.position, 0.6f);
    }

    private void DrawTarget()
    {
        if (!DebugSettings.Instance.showCreatureTargets) return;
        if (ai == null) return;

        Vector3 target;

        if (ai.HasFoodTarget(out target) || ai.HasMoveTarget(out target))
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, target);
            Gizmos.DrawSphere(target, 0.3f);
        }
    }

    private void DrawHungerBar()
    {
        if (!DebugSettings.Instance.showHungerBars) return;

        float ratio = creature.hunger / creature.stats.maxHunger;

        Vector3 barPos = transform.position + Vector3.up * 1.2f;
        Vector3 barSize = new Vector3(1f * ratio, 0.1f, 0.1f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawCube(barPos, barSize);
    }

    private void DrawGenomeInfo()
    {
        if (!DebugSettings.Instance.showGenomeInfo) return;
        if (creature.genome == null) return;

#if UNITY_EDITOR
        Vector3 labelPos = transform.position + Vector3.up * 1.5f;
        
        string genomeText = $"Speed: {creature.genome.speedMultiplier:F2}\n" +
                           $"Hunger Eff: {creature.genome.hungerEfficiency:F2}\n" +
                           $"Attack: {creature.genome.attackMultiplier:F2}\n" +
                           $"Age: {creature.age:F1}s";

        UnityEditor.Handles.Label(labelPos, genomeText, GetGenomeStyle());
#endif
    }

#if UNITY_EDITOR
    private GUIStyle GetGenomeStyle()
    {
        GUIStyle style = new GUIStyle();
        style.normal.textColor = creature.species == SpeciesType.Predator 
            ? new Color(1f, 0.5f, 0.5f) 
            : new Color(0.5f, 1f, 0.5f);
        style.fontSize = 10;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleLeft;
        return style;
    }
#endif
}