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

    [Header("Predation")]
    public float huntRange = 12f;
    public float attackDistance = 1.5f;

    private Creature targetPrey;

    private List<SpatialEntity> nearby = new List<SpatialEntity>();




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
    // THINK PHASE (Decision Making)
    // ========================================
    private void Think()
    {
        thinkTimer -= Time.deltaTime;
        if (thinkTimer > 0f) return;

        // =========================
        // PREDATOR LOGIC
        // =========================
        if (creature.species == SpeciesType.Predator)
        {
            // Only hunt when hungry
            if (creature.hunger <= hungerThreshold)
            {
                if (targetPrey == null)
                    targetPrey = FindClosestPrey();
            }
            else
            {
                // Not hungry → stop hunting
                targetPrey = null;

                if (!hasTarget)
                {
                    waitTimer -= thinkInterval;
                    if (waitTimer <= 0f)
                        PickNewTarget();
                }
            }

            thinkTimer = thinkInterval;
            return;
        }

        // =========================
        // HERBIVORE LOGIC
        // =========================
        if (creature.hunger <= hungerThreshold)
        {
            if (targetFood == null)
                targetFood = FindClosestFood();
        }
        else
        {
            targetFood = null;

            if (!hasTarget)
            {
                waitTimer -= thinkInterval;
                if (waitTimer <= 0f)
                    PickNewTarget();
            }
        }

        thinkTimer = thinkInterval;
    }

    private Creature FindClosestPrey()
    {
        if (SpatialGrid.Instance == null) return null;

        SpatialGrid.Instance.Query(
            transform.position,
            huntRange,
            nearby
        );

        Creature closest = null;
        float minDist = float.MaxValue;

        foreach (var e in nearby)
        {
            Creature c = e.GetComponent<Creature>();
            if (c == null || c == creature) continue;
            if (c.species != SpeciesType.Herbivore) continue;

            float d = (c.transform.position - transform.position).sqrMagnitude;
            if (d < minDist)
            {
                minDist = d;
                closest = c;
            }
        }

        return closest;
    }


    // ========================================
    // ACT PHASE (Movement & Actions)
    // ========================================
    private void Act()
    {
        // Priority 1: Predator hunting
        if (targetPrey != null)
        {
            MoveTo(targetPrey.transform.position);

            float dist = Vector3.Distance(transform.position, targetPrey.transform.position);
            if (dist <= attackDistance)
            {
                creature.Attack(targetPrey);
            }

            return;
        }

        // Priority 2: Herbivore food
        if (targetFood != null)
        {
            MoveToFood();
            return;
        }

        // Priority 3: Wander
        if (hasTarget)
        {
            MoveToTarget();
        }

    }

    // ========================================
    // MOVEMENT
    // ========================================
    private void MoveTo(Vector3 destination)
    {
        Vector3 direction = destination - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= stopDistance)
        {
            hasTarget = false;
            waitTimer = Random.Range(minWaitTime, maxWaitTime);
            return;
        }

        Vector3 move = direction.normalized * creature.stats.moveSpeed * Time.deltaTime;
        transform.position += move;

        if (move != Vector3.zero)
        {
            Quaternion rot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, 8f * Time.deltaTime);
        }
    }

    private void MoveToFood()
    {
        if (targetFood == null) return;

        Vector3 direction = targetFood.transform.position - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= eatDistance)
        {
            creature.Eat(targetFood.nutrition);
            targetFood.Consume();
            targetFood = null;
            hasTarget = false;
            return;
        }

        Vector3 move = direction.normalized * creature.stats.moveSpeed * Time.deltaTime;
        transform.position += move;

        if (move != Vector3.zero)
        {
            Quaternion rot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, 8f * Time.deltaTime);
        }
    }

    private void MoveToTarget()
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance <= stopDistance)
        {
            hasTarget = false;
            waitTimer = Random.Range(minWaitTime, maxWaitTime);
            return;
        }

        Vector3 move = direction.normalized * creature.stats.moveSpeed * Time.deltaTime;
        transform.position += move;

        if (move != Vector3.zero)
        {
            Quaternion rot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, 8f * Time.deltaTime);
        }
    }

    private void PickNewTarget()
    {
        Vector2 rand = Random.insideUnitCircle * creature.stats.wanderRadius;
        Vector3 target = transform.position + new Vector3(rand.x, 0f, rand.y);

        if (WorldBounds.Instance != null)
            target = WorldBounds.Instance.ClampPosition(target);

        targetPosition = target;
        hasTarget = true;
    }

    private Food FindClosestFood()
    {
        if (SpatialGrid.Instance == null) return null;

        SpatialGrid.Instance.Query(
            transform.position,
            huntRange,
            nearby
        );

        Food closest = null;
        float minDist = float.MaxValue;

        foreach (var e in nearby)
        {
            Food food = e.GetComponent<Food>();
            if (food == null) continue;

            float d = (food.transform.position - transform.position).sqrMagnitude;
            if (d < minDist)
            {
                minDist = d;
                closest = food;
            }
        }

        return closest;
    }


    public bool HasFoodTarget(out Vector3 target)
    {
        if (targetFood != null)
        {
            target = targetFood.transform.position;
            return true;
        }

        target = Vector3.zero;
        return false;
    }

    public bool HasMoveTarget(out Vector3 target)
    {
        if (hasTarget)
        {
            target = targetPosition;
            return true;
        }

        target = Vector3.zero;
        return false;
    }

}
