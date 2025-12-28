using UnityEngine;
using System;

public class Food : MonoBehaviour
{
    public static event Action<Food> OnFoodConsumed;

    [Header("Food Value")]
    public float nutrition = 40f;

    public void Consume()
    {
        OnFoodConsumed?.Invoke(this);
        Destroy(gameObject);
    }
}
