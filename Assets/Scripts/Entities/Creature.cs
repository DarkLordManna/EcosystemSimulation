using UnityEngine;
using System;
[RequireComponent(typeof(SpatialEntity))]

public class Creature : MonoBehaviour
{
    [Header("Data")]
    public CreatureStats stats;

    [Header("Runtime State")]
    public float health;
    public float hunger;

    [Header("Species")]
    public SpeciesType species;

    public static event Action<Creature> OnCreatureDied;

    private float attackTimer;
    private bool isDead;

    [Header("Evolution")]
    [NonSerialized]
    public Genome genome;

    public float age;
    public float reproductionCooldown = 15f;

    private float reproductionTimer;
    private float reproductionCheckTimer = 1f;

    [SerializeField] private GameObject hudPrefab;

    private void Start()
    {
        if (hudPrefab != null)
        {
            var hud = Instantiate(hudPrefab, transform.position, Quaternion.identity, transform);
            hud.transform.localPosition = Vector3.up * 2.2f;

            var hudLogic = hud.GetComponent<CreatureHUD>();
            if (hudLogic != null)
            {
                hudLogic.Bind(this);
            }

            // Set initial state based on toggle
            hud.SetActive(CreatureHUDToggle.Visible);
        }
    }


    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        health = stats.maxHealth;
        hunger = stats.maxHunger;
        species = stats.species;
        isDead = false;
        genome = Genome.CreateRandom();

        reproductionTimer = reproductionCooldown;
        if (float.IsNaN(hunger) || float.IsInfinity(hunger))
        {
            hunger = stats.maxHunger;
        }
        if (genome == null ||
            genome.attackMultiplier <= 0f ||
            genome.hungerEfficiency <= 0f)
        {
            genome = Genome.CreateRandom();
        }


    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (isDead) return;

        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        UpdateHunger();
        CheckDeath();

        age += Time.deltaTime;
        reproductionTimer -= Time.deltaTime;

        HandleReproduction();

    }

    private void UpdateHunger()
    {
        float efficiency = Mathf.Max(genome.hungerEfficiency, 0.1f);
        float decay = stats.hungerDecayRate / efficiency;

        hunger -= decay * Time.deltaTime;
        hunger = Mathf.Clamp(hunger, 0f, stats.maxHunger);
    }


    private void CheckDeath()
    {
        if (hunger <= 0f && age > 2f)
        {
            Die(null);
        }

    }

    private void HandleReproduction()
    {
        reproductionCheckTimer -= Time.deltaTime;
        if (reproductionCheckTimer > 0f) return;

        reproductionCheckTimer = 1f; // check once per second

        if (ReproductionSystem.Instance != null && CanReproduce())
        {
            ReproductionSystem.Instance.TryReproduce(this);
        }
    }


    private void Die(Creature killer)
    {
        if (isDead) return;
        isDead = true;

        // 🔥 IMPORTANT PART: predator gains nutrition on kill
        if (killer != null && killer.species == SpeciesType.Predator)
        {
            killer.Eat(stats.nutritionValue);
        }

        OnCreatureDied?.Invoke(this);
        Destroy(gameObject);
    }

    public void Eat(float nutrition)
    {
        hunger += nutrition;
        hunger = Mathf.Clamp(hunger, 0f, stats.maxHunger);
    }

    public void Attack(Creature target)
    {
        if (attackTimer > 0f) return;
        if (target == null || target.isDead) return;

        target.TakeDamage(stats.attackDamage * genome.attackMultiplier, this);

        attackTimer = stats.attackCooldown;
    }

    public void TakeDamage(float amount, Creature attacker)
    {
        if (isDead) return;

        health -= amount;

        if (health <= 0f)
        {
            Die(attacker);
        }
    }

    public bool CanReproduce()
    {
        return hunger > stats.maxHunger * 0.8f &&
               reproductionTimer <= 0f &&
               age > 5f;
    }


    public void ResetReproduction()
    {
        reproductionTimer = reproductionCooldown;
    }

    public float Health01 => health / stats.maxHealth;
    public float Hunger01 => hunger / stats.maxHunger;

}
