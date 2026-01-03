using UnityEngine;

public class PerformanceMonitor : MonoBehaviour
{
    [Header("Display")]
    public bool showStats = true;
    public int fontSize = 16;
    public Color textColor = Color.white;

    [Header("FPS Settings")]
    public float updateInterval = 0.5f;

    private float fps;
    private float timer;
    private int frameCount;

    private GUIStyle style;

    private void Start()
    {
        style = new GUIStyle
        {
            fontSize = fontSize,
            normal = { textColor = textColor }
        };
    }

    private void Update()
    {
        frameCount++;
        timer += Time.deltaTime;

        if (timer >= updateInterval)
        {
            fps = frameCount / timer;
            frameCount = 0;
            timer = 0f;
        }
    }

    private void OnGUI()
    {
        if (!showStats) return;

        // int entityCount = FindObjectsOfType<Creature>().Length;

        // GUILayout.Label($"Time Scale: {Time.timeScale:F2}", style);

        // GUILayout.BeginArea(new Rect(10, 10, 300, 100));
        // GUILayout.Label($"FPS: {fps:F1}", style);
        // GUILayout.Label($"Entities: {entityCount}", style);
        // GUILayout.EndArea();
    }
}
