using UnityEngine;

public class FoodDebugDrawer : MonoBehaviour
{
    private void OnDrawGizmos()
    {
        if (DebugSettings.Instance == null) return;
        if (!DebugSettings.Instance.debugEnabled) return;
        if (!DebugSettings.Instance.showFoodRadius) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 1.2f);
    }
}
