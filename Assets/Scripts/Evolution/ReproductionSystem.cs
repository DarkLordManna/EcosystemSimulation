using UnityEngine;

public class ReproductionSystem : MonoBehaviour
{
    public static ReproductionSystem Instance;

    [Header("Evolution")]
    public float mutationRate = 0.1f;
    public float reproductionCost = 30f;

    private void Awake()
    {
        Instance = this;
    }

    public void TryReproduce(Creature parent)
    {
        if (!parent.CanReproduce()) return;

        // Reduce parent's hunger (cost of reproduction)
        parent.hunger = Mathf.Max(
        parent.hunger - reproductionCost,
        parent.stats.maxHunger * 0.25f
        );
        parent.ResetReproduction();


        EntityManager manager = FindObjectOfType<EntityManager>();
        if (manager == null) return;

        manager.SpawnOffspring(parent);
    }
}
