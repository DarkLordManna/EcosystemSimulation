using UnityEngine;

public class Creature : MonoBehaviour
{
    [Header("Data")]
    public CreatureStats stats;

    [Header("Runtime State")]
    public float health;
    public float hunger;

    private void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        health = stats.maxHealth;
        hunger = stats.maxHunger;
    }

    private void Update()
    {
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
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
