using UnityEngine;
using System.Collections.Generic;

public class SpatialDebugDrawer : MonoBehaviour
{


    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;
        SpatialGrid grid = SpatialGrid.Instance;
        SpatialDebugSettings settings = SpatialDebugSettings.Instance;

        if (grid == null || settings == null) return;
        if (!settings.debugEnabledSpatial) return;



        DrawGrid(grid, settings);

        DrawHeatmaps(grid, settings);

    }

    private void DrawGrid(SpatialGrid grid, SpatialDebugSettings settings)

    {
        if (!settings.showGrid) return;

        Gizmos.color = Color.gray;

        float size = grid.cellSize;
        Vector3 camPos = Camera.main.transform.position;

        int range = 20;
        int cx = Mathf.FloorToInt(camPos.x / size);
        int cz = Mathf.FloorToInt(camPos.z / size);

        for (int x = -range; x <= range; x++)
        {
            for (int z = -range; z <= range; z++)
            {
                Vector3 center = new Vector3(
                    (cx + x + 0.5f) * size,
                    0f,
                    (cz + z + 0.5f) * size
                );

                Gizmos.DrawWireCube(
                    center,
                    new Vector3(size, 0.01f, size)
                );
            }
        }
    }

    private void DrawHeatmaps(SpatialGrid grid, SpatialDebugSettings settings)

    {
        foreach (var kv in grid.DebugCells)
        {
            Vector3 center = kv.Key;
            SpatialGrid.CellStats stats = kv.Value;

            float intensity = 0f;
            Color color = Color.clear;

            if (settings.showCreatureDensity)
            {
                intensity = Mathf.Clamp01(stats.creatures / settings.maxDensity);
                color = Color.Lerp(Color.green, Color.red, intensity);
            }

            if (settings.showPredatorPressure)
            {
                intensity = Mathf.Clamp01(stats.predators / settings.maxDensity);
                color = Color.Lerp(Color.blue, Color.red, intensity);
            }

            if (settings.showFoodDensity)
            {
                intensity = Mathf.Clamp01(stats.food / settings.maxDensity);
                color = Color.Lerp(Color.yellow, Color.red, intensity);
            }

            Gizmos.color = new Color(color.r, color.g, color.b, 0.4f);

            Gizmos.DrawCube(
                center + Vector3.up * settings.heatmapHeight,
                new Vector3(grid.cellSize, 0.02f, grid.cellSize)
            );
        }
    }
}
