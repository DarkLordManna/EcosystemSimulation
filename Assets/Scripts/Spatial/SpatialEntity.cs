using UnityEngine;

public class SpatialEntity : MonoBehaviour
{
    [HideInInspector]
    public Vector2Int currentCell;

    private bool registered;

    private void Start()
    {
        TryRegister();
    }

    private void TryRegister()
    {
        if (registered) return;

        if (SpatialGrid.Instance != null)
        {
            SpatialGrid.Instance.Register(this);
            registered = true;
        }
    }

    private void OnDisable()
    {
        if (registered && SpatialGrid.Instance != null)
            SpatialGrid.Instance.Unregister(this);

        registered = false;
    }

    private void LateUpdate()
    {
        if (!registered)
        {
            TryRegister();
            return;
        }

        if (SpatialGrid.Instance != null)
            SpatialGrid.Instance.UpdateEntityCell(this);
    }

}
