using UnityEngine;

public class EntityManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject creaturePrefab;
    public int initialSpawnCount = 50;
    public Vector2 spawnAreaSize = new Vector2(50f, 50f);

    [Header("Debug")]
    public bool drawSpawnArea = true;

    private void Start()
    {
        SpawnInitialCreatures();
    }

    private void SpawnInitialCreatures()
    {
        for (int i = 0; i < initialSpawnCount; i++)
        {
            Vector3 position = GetRandomSpawnPosition();
            Instantiate(creaturePrefab, position, Quaternion.identity, transform);
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float x = Random.Range(-spawnAreaSize.x * 0.5f, spawnAreaSize.x * 0.5f);
        float z = Random.Range(-spawnAreaSize.y * 0.5f, spawnAreaSize.y * 0.5f);
        return new Vector3(x, 0f, z);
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
}
