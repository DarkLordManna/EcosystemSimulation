using UnityEngine;

public class WorldBounds : MonoBehaviour
{
    public static WorldBounds Instance;

    [Header("World Size")]
    public Vector2 size = new Vector2(50f, 50f);

    public float MinX => transform.position.x - size.x * 0.5f;
    public float MaxX => transform.position.x + size.x * 0.5f;
    public float MinZ => transform.position.z - size.y * 0.5f;
    public float MaxZ => transform.position.z + size.y * 0.5f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public Vector3 ClampPosition(Vector3 position)
    {
        position.x = Mathf.Clamp(position.x, MinX, MaxX);
        position.z = Mathf.Clamp(position.z, MinZ, MaxZ);
        return position;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(size.x, 0.1f, size.y)
        );
    }
}
