using UnityEngine;

public class FoodManager : MonoBehaviour
{
    [Header("Food Settings")]
    public GameObject foodPrefab;
    public int maxFoodCount = 100;
    public float respawnDelay = 2f;

    private int currentFoodCount;

    private void OnEnable()
    {
        Food.OnFoodConsumed += HandleFoodConsumed;
    }

    private void OnDisable()
    {
        Food.OnFoodConsumed -= HandleFoodConsumed;
    }

    private void Start()
    {
        for (int i = 0; i < maxFoodCount; i++)
        {
            SpawnFood();
        }
    }

    private void SpawnFood()
    {
        Vector3 position = GetRandomPosition();
        Instantiate(foodPrefab, position, Quaternion.identity, transform);
        currentFoodCount++;
    }

    private void HandleFoodConsumed(Food food)
    {
        currentFoodCount--;
        Invoke(nameof(SpawnFood), respawnDelay);
    }

    private Vector3 GetRandomPosition()
    {
        if (WorldBounds.Instance == null)
            return Vector3.zero;

        float x = Random.Range(WorldBounds.Instance.MinX, WorldBounds.Instance.MaxX);
        float z = Random.Range(WorldBounds.Instance.MinZ, WorldBounds.Instance.MaxZ);
        return new Vector3(x, 0f, z);
    }
}
