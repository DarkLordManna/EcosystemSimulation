using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Creature))]
public class WanderAI : MonoBehaviour
{
    private Creature creature;
    private Vector3 targetPosition;
    private bool hasTarget;

    [Header("Wander Settings")]
    public float stopDistance = 0.5f;
    public float minWaitTime = 0.5f;
    public float maxWaitTime = 2f;

    private float waitTimer;

    [Header("Food Seeking")]
    public float hungerThreshold = 40f;
    public float eatDistance = 1.2f;

    private Food targetFood;

    [Header("Optimization")]
    public float thinkInterval = 0.25f;

    private float thinkTimer;

    private void Awake()
    {
        creature = GetComponent<Creature>();
    }

    private void Start()
    {
        PickNewTarget();
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        Think();
        Act();
    }

    // ========================================
    // THINK PHASE (Throttled - Decision Making)
    // ========================================
    private void Think()
    {
        thinkTimer -= Time.deltaTime;
        if (thinkTimer > 0f) return;

        // Decide what to do based on hunger
        if (creature.hunger <= hungerThreshold)
        {
            // Hungry - find food if we don't have a target
            if (targetFood == null)
            {
                targetFood = FindClosestFood();
            }
        }
        else
        {
            // Not hungry - wander
            if (!hasTarget)
            {
                waitTimer -= thinkInterval;
                if (waitTimer <= 0f)
                {
                    PickNewTarget();
                }
            }
        }

        thinkTimer = thinkInterval;
    }

    // ========================================
    // ACT PHASE (Every Frame - Movement Execution)
    // ========================================
    private void Act()
    {
        // Priority: Food seeking over wandering
        if (targetFood != null)
        {
            MoveToFood();
        }
        else if (hasTarget)
        {
            MoveToTarget();
        }
    }

    private void MoveToFood()
    {
        Vector3 direction = targetFood.transform.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        // Check if close enough to eat
        if (distance <= eatDistance)
        {
            creature.Eat(targetFood.nutrition);
            targetFood.Consume();
            targetFood = null;
            hasTarget = false;
            return;
        }

        // Move toward food
        Vector3 move = direction.normalized * creature.stats.moveSpeed * Time.deltaTime;
        transform.position += move;

        // Rotate toward food
        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 8f * Time.deltaTime);
        }
    }

    private void MoveToTarget()
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        // Check if reached target
        if (distance <= stopDistance)
        {
            hasTarget = false;
            waitTimer = Random.Range(minWaitTime, maxWaitTime);
            return;
        }

        // Move toward target
        Vector3 move = direction.normalized * creature.stats.moveSpeed * Time.deltaTime;
        transform.position += move;

        // Rotate toward movement
        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 8f * Time.deltaTime);
        }
    }

    private void PickNewTarget()
    {
        Vector2 randomPoint = Random.insideUnitCircle * creature.stats.wanderRadius;
        Vector3 rawTarget = transform.position + new Vector3(randomPoint.x, 0f, randomPoint.y);

        if (WorldBounds.Instance != null)
        {
            rawTarget = WorldBounds.Instance.ClampPosition(rawTarget);
        }

        targetPosition = rawTarget;
        hasTarget = true;
    }

    private Food FindClosestFood()
    {
        if (FoodManager.Instance == null)
            return null;

        List<Food> foods = FoodManager.Instance.Foods;

        Food closest = null;
        float minDist = float.MaxValue;

        for (int i = 0; i < foods.Count; i++)
        {
            Food food = foods[i];
            if (food == null) continue; // Skip destroyed food

            float dist = (food.transform.position - transform.position).sqrMagnitude;

            if (dist < minDist)
            {
                minDist = dist;
                closest = food;
            }
        }

        return closest;
    }
}