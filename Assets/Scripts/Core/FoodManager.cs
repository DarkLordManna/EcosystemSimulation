using UnityEngine;
using System.Collections.Generic;

public class FoodManager : MonoBehaviour
{
    [Header("Food Settings")]
    public GameObject foodPrefab;
    public int maxFoodCount = 100;
    public float respawnDelay = 2f;

    private int currentFoodCount;

    public static FoodManager Instance;
    public List<Food> Foods = new List<Food>();
    private Queue<Food> foodPool = new Queue<Food>();

    public int CurrentFoodCount => currentFoodCount;


    private void Awake()
    {
        Instance = this;
    }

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
        Food food = null;

        // Try to get a valid food object from the pool
        while (foodPool.Count > 0)
        {
            Food pooledFood = foodPool.Dequeue();
            
            // Check if the pooled object still exists
            if (pooledFood != null)
            {
                food = pooledFood;
                food.gameObject.SetActive(true);
                break;
            }
        }

        // If no valid pooled object found, create a new one
        if (food == null)
        {
            GameObject obj = Instantiate(foodPrefab, Vector3.zero, Quaternion.identity, transform);
            food = obj.GetComponent<Food>();
        }

        food.transform.position = GetRandomPosition();
        Foods.Add(food);
        currentFoodCount++;
    }

    private void HandleFoodConsumed(Food food)
    {
        if (food == null) return;

        Foods.Remove(food);
        food.gameObject.SetActive(false);
        foodPool.Enqueue(food);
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