using UnityEngine;

public class TimeManager : MonoBehaviour
{
    [Header("Time Settings")]
    public float[] timeScales = { 0.25f, 0.5f, 1f, 2f, 5f };
    public int defaultIndex = 2; // 1x

    private int currentIndex;
    private bool isPaused;

    private void Start()
    {
        currentIndex = defaultIndex;
        ApplyTimeScale();
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        // Pause / Resume
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TogglePause();
        }

        // Speed down
        if (Input.GetKeyDown(KeyCode.Comma))
        {
            DecreaseSpeed();
        }

        // Speed up
        if (Input.GetKeyDown(KeyCode.Period))
        {
            IncreaseSpeed();
        }

        // Step simulation (only when paused)
        if (Input.GetKeyDown(KeyCode.Slash) && isPaused)
        {
            Step();
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            ApplyTimeScale();
        }
    }

    private void IncreaseSpeed()
    {
        if (isPaused) return;

        currentIndex = Mathf.Min(currentIndex + 1, timeScales.Length - 1);
        ApplyTimeScale();
    }

    private void DecreaseSpeed()
    {
        if (isPaused) return;

        currentIndex = Mathf.Max(currentIndex - 1, 0);
        ApplyTimeScale();
    }

    private void ApplyTimeScale()
    {
        Time.timeScale = timeScales[currentIndex];
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
    }

    private void Step()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = 0.02f;
        Invoke(nameof(PauseAfterStep), 0f);
    }

    private void PauseAfterStep()
    {
        Time.timeScale = 0f;
    }

    public float GetCurrentTimeScale()
    {
        return isPaused ? 0f : timeScales[currentIndex];
    }

    public bool IsPaused()
    {
        return isPaused;
    }
}
