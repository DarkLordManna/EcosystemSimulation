using UnityEngine;

public class TimeController : MonoBehaviour
{
    public static TimeController Instance;

    public float SimulationTime { get; private set; }

    private void Awake()
    {
        Instance = this;
        SetTimeScale(1f);
    }

    private void Update()
    {
        if (Time.timeScale > 0f)
            SimulationTime += Time.unscaledDeltaTime;
    }

    public void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
        Time.fixedDeltaTime = 0.02f * scale;
    }

    public void Pause()
    {
        SetTimeScale(0f);
    }

    public void Resume()
    {
        SetTimeScale(1f);
    }
}
