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
}
