using UnityEngine;
using System;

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
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        if (isDead) return;

        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        UpdateHunger();
        CheckDeath();
    }

    private void UpdateHunger()
    {
        hunger -= stats.hungerDecayRate * Time.deltaTime;
        hunger = Mathf.Clamp(hunger, 0f, stats.maxHunger);
    }

    private void CheckDeath()
    {
        if (hunger <= 0f)
        {
            Die(null); // died from starvation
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

        target.TakeDamage(stats.attackDamage, this);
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
}
