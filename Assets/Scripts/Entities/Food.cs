using UnityEngine;
using System;

[RequireComponent(typeof(SpatialEntity))]
public class Food : MonoBehaviour
{
    public static event Action<Food> OnFoodConsumed;

    [Header("Food Value")]
    public float nutrition = 40f;

    public void Consume()
    {
        OnFoodConsumed?.Invoke(this);
    }
}
