using UnityEngine;
using System;

public class Creature : MonoBehaviour
{
    [Header("Data")]
    public CreatureStats stats;

    [Header("Runtime State")]
    public float health;
    public float hunger;

    public static event Action<Creature> OnCreatureDied;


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
        if (Time.timeScale == 0f) return;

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
        OnCreatureDied?.Invoke(this);
        Destroy(gameObject);
    }

    public void Eat(float nutrition)
    {
        hunger += nutrition;
        hunger = Mathf.Clamp(hunger, 0f, stats.maxHunger);
    }


}
