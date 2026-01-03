using UnityEngine;
using System.Collections;

public class EntityManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject herbivorePrefab;
    public GameObject predatorPrefab;
    public int initialSpawnCount = 100;
    public Vector2 spawnAreaSize = new Vector2(50f, 50f);

    [Header("Population Control")]
    public int maxPopulation = 100;
    public float respawnCheckInterval = 0.5f;

    [Header("Debug")]
    public bool drawSpawnArea = true;

    private int currentPopulation;
    public int CurrentPopulation => currentPopulation;

    private void Awake()
    {
        // Sync population with existing creatures (VERY IMPORTANT)
        currentPopulation = FindObjectsOfType<Creature>().Length;
    }

    private void OnEnable()
    {
        Creature.OnCreatureDied += HandleCreatureDeath;
    }

    private void OnDisable()
    {
        Creature.OnCreatureDied -= HandleCreatureDeath;
    }

    private void Start()
    {
        SpawnInitialCreatures();
        if (SpatialGrid.Instance == null)
        {
            new GameObject("SpatialGrid").AddComponent<SpatialGrid>();
        }

    }

    private void SpawnInitialCreatures()
    {
        int spawnAmount = Mathf.Min(initialSpawnCount, maxPopulation - currentPopulation);

        for (int i = 0; i < spawnAmount; i++)
        {
            SpawnCreature();
        }
    }

    private void SpawnCreature()
    {
        if (currentPopulation >= maxPopulation)
            return;

        Vector3 position = GetRandomSpawnPosition();
        GameObject prefab = Random.value < 0.2f ? predatorPrefab : herbivorePrefab;

        Instantiate(prefab, position, Quaternion.identity, transform);
        currentPopulation++;
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float x = Random.Range(-spawnAreaSize.x * 0.5f, spawnAreaSize.x * 0.5f);
        float z = Random.Range(-spawnAreaSize.y * 0.5f, spawnAreaSize.y * 0.5f);
        return new Vector3(x, 0f, z);
    }

    private void HandleCreatureDeath(Creature creature)
    {
        currentPopulation = Mathf.Max(0, currentPopulation - 1);
    }

    private void OnDrawGizmosSelected()
    {
        if (!drawSpawnArea) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(
            Vector3.zero,
            new Vector3(spawnAreaSize.x, 0.1f, spawnAreaSize.y)
        );
    }

    public void SpawnOffspring(Creature parent)
    {
        if (currentPopulation >= maxPopulation)
            return;

        Vector3 pos = parent.transform.position + Random.insideUnitSphere * 2f;
        pos.y = 0f;

        GameObject prefab =
            parent.species == SpeciesType.Predator
            ? predatorPrefab
            : herbivorePrefab;

        GameObject obj = Instantiate(prefab, pos, Quaternion.identity, transform);
        Creature child = obj.GetComponent<Creature>();

        child.genome = Genome.Inherit(parent.genome, ReproductionSystem.Instance.mutationRate);

        currentPopulation++;
    }

    public int PredatorCount
    {
        get
        {
            int count = 0;
            foreach (var c in FindObjectsOfType<Creature>())
                if (c.species == SpeciesType.Predator)
                    count++;
            return count;
        }
    }

    public int HerbivoreCount
    {
        get
        {
            int count = 0;
            foreach (var c in FindObjectsOfType<Creature>())
                if (c.species == SpeciesType.Herbivore)
                    count++;
            return count;
        }
    }

}
