using UnityEngine;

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
        HandleBehavior();

    }

    private void HandleMovement()
    {
        if (!hasTarget)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                PickNewTarget();
            }
            return;
        }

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

        // Optional: rotate toward movement
        if (move != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 8f * Time.deltaTime);
        }
    }

    private void HandleBehavior()
    {
        if (creature.hunger <= hungerThreshold)
        {
            SeekFood();
        }
        else
        {
            HandleMovement();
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

    private void SeekFood()
    {
        if (targetFood == null)
        {
            targetFood = FindClosestFood();
            if (targetFood == null)
                return;
        }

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
    }

    private Food FindClosestFood()
    {
        Food[] foods = FindObjectsOfType<Food>();
        Food closest = null;
        float minDist = float.MaxValue;

        foreach (Food food in foods)
        {
            float dist = Vector3.Distance(transform.position, food.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = food;
            }
        }

        return closest;
    }



}
