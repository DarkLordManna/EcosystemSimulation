using UnityEngine;

[System.Serializable]
public class Genome
{
    [Header("Traits")]
    public float speedMultiplier = 1f;
    public float hungerEfficiency = 1f;
    public float attackMultiplier = 1f;

    public static Genome CreateRandom()
    {
        return new Genome
        {
            speedMultiplier = Random.Range(0.8f, 1.2f),
            hungerEfficiency = Random.Range(0.8f, 1.2f),
            attackMultiplier = Random.Range(0.8f, 1.2f)
        };
    }

    public static Genome Inherit(Genome parent, float mutationRate)
    {
        // Child starts with EXACT parent stats
        return new Genome
        {
            speedMultiplier = Mutate(parent.speedMultiplier, mutationRate),
            hungerEfficiency = Mutate(parent.hungerEfficiency, mutationRate),
            attackMultiplier = Mutate(parent.attackMultiplier, mutationRate)
        };
    }

    private static float Mutate(float parentValue, float mutationRate)
    {
        // Start with parent's exact value
        float childValue = parentValue;

        // Only mutate if random chance hits
        if (Random.value < mutationRate)
        {
            childValue += Random.Range(-0.1f, 0.1f);
        }

        // Safety checks
        if (float.IsNaN(childValue) || float.IsInfinity(childValue))
            childValue = parentValue; // Fallback to parent value, not 1f

        return Mathf.Clamp(childValue, 0.5f, 2f);
    }

    // Helper method to copy genome exactly (no mutation)
    public Genome Clone()
    {
        return new Genome
        {
            speedMultiplier = this.speedMultiplier,
            hungerEfficiency = this.hungerEfficiency,
            attackMultiplier = this.attackMultiplier
        };
    }
}