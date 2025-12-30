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
        return new Genome
        {
            speedMultiplier = Mutate(parent.speedMultiplier, mutationRate),
            hungerEfficiency = Mutate(parent.hungerEfficiency, mutationRate),
            attackMultiplier = Mutate(parent.attackMultiplier, mutationRate)
        };
    }

    private static float Mutate(float value, float rate)
{
    if (Random.value < rate)
        value += Random.Range(-0.1f, 0.1f);

    if (float.IsNaN(value) || float.IsInfinity(value))
        value = 1f;

    return Mathf.Clamp(value, 0.5f, 2f);
}


}
