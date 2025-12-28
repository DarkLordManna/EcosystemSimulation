using UnityEngine;

[CreateAssetMenu(menuName = "Ecosystem/Creature Stats")]
public class CreatureStats : ScriptableObject
{
    [Header("Vitals")]
    public float maxHealth = 100f;
    public float maxHunger = 100f;

    [Header("Consumption")]
    public float hungerDecayRate = 1f; // per second

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float wanderRadius = 10f;
}
