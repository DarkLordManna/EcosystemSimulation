using UnityEngine;
using System.Collections.Generic;

public class SpatialGrid : MonoBehaviour
{
    public static SpatialGrid Instance;

    [Header("Grid Settings")]
    public float cellSize = 5f;

    private Dictionary<Vector2Int, HashSet<SpatialEntity>> grid =
        new Dictionary<Vector2Int, HashSet<SpatialEntity>>();

    private void Awake()
    {
        Instance = this;
    }

    public Vector2Int GetCell(Vector3 position)
    {
        int x = Mathf.FloorToInt(position.x / cellSize);
        int z = Mathf.FloorToInt(position.z / cellSize);
        return new Vector2Int(x, z);
    }

    public void Register(SpatialEntity entity)
    {
        Vector2Int cell = GetCell(entity.transform.position);

        if (!grid.TryGetValue(cell, out var set))
        {
            set = new HashSet<SpatialEntity>();
            grid[cell] = set;
        }

        set.Add(entity);

        entity.currentCell = cell;
        UpdateDebugStats(entity, +1);

    }

    public void Unregister(SpatialEntity entity)
    {
        if (grid.TryGetValue(entity.currentCell, out var set))
        {
            set.Remove(entity);
            if (set.Count == 0)
                grid.Remove(entity.currentCell);
        }
        UpdateDebugStats(entity, -1);

    }

    public void UpdateEntityCell(SpatialEntity entity)
    {
        Vector2Int newCell = GetCell(entity.transform.position);
        if (newCell == entity.currentCell) return;

        Unregister(entity);
        Register(entity);
    }

    public void Query(
        Vector3 position,
        float range,
        List<SpatialEntity> results)
    {
        results.Clear();

        int radius = Mathf.CeilToInt(range / cellSize);
        Vector2Int center = GetCell(position);

        for (int x = -radius; x <= radius; x++)
        {
            for (int z = -radius; z <= radius; z++)
            {
                Vector2Int cell = center + new Vector2Int(x, z);
                if (!grid.TryGetValue(cell, out var set)) continue;

                foreach (var e in set)
                {
                    if ((e.transform.position - position).sqrMagnitude <= range * range)
                        results.Add(e);
                }
            }
        }
    }
    public struct CellStats
    {
        public int creatures;
        public int predators;
        public int food;
    }
    public Dictionary<Vector3, CellStats> DebugCells =
    new Dictionary<Vector3, CellStats>();

    private void UpdateDebugStats(SpatialEntity entity, int delta)
    {
        Vector2Int cell = entity.currentCell;
        Vector3 key = new Vector3(
            (cell.x + 0.5f) * cellSize,
            0f,
            (cell.y + 0.5f) * cellSize
        );

        DebugCells.TryGetValue(key, out var stats);

        if (entity.GetComponent<Creature>() != null)
        {
            stats.creatures += delta;

            if (entity.GetComponent<Creature>().species == SpeciesType.Predator)
                stats.predators += delta;
        }

        if (entity.GetComponent<Food>() != null)
            stats.food += delta;

        if (stats.creatures <= 0 && stats.food <= 0)
            DebugCells.Remove(key);
        else
            DebugCells[key] = stats;
    }


}
