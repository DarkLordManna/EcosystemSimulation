using UnityEngine;

public class SimulationHUD : MonoBehaviour
{
    private EntityManager entityManager;
    private FoodManager foodManager;
    private TimeController timeController;

    private void Start()
    {
        entityManager = FindObjectOfType<EntityManager>();
        foodManager = FoodManager.Instance;
        timeController = TimeController.Instance;
    }

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 260, 300), GUI.skin.box);

        GUILayout.Label("SIMULATION");

        GUILayout.Space(5);
        GUILayout.Label($"Time: {timeController.SimulationTime:F1}s");

        GUILayout.Space(10);
        GUILayout.Label("Speed");

        GUILayout.BeginHorizontal();
        if (GUILayout.Button("0.5x")) timeController.SetTimeScale(0.5f);
        if (GUILayout.Button("1x")) timeController.SetTimeScale(1f);
        if (GUILayout.Button("2x")) timeController.SetTimeScale(2f);
        if (GUILayout.Button("5x")) timeController.SetTimeScale(5f);
        GUILayout.EndHorizontal();

        GUILayout.Space(10);

        if (GUILayout.Button(Time.timeScale == 0f ? "Resume" : "Pause"))
        {
            if (Time.timeScale == 0f)
                timeController.Resume();
            else
                timeController.Pause();
        }

        GUILayout.Space(15);
        GUILayout.Label("ECOSYSTEM");

        if (entityManager != null)
        {
            GUILayout.Label($"Population: {entityManager.CurrentPopulation}");
            GUILayout.Label($"Herbivores: {entityManager.HerbivoreCount}");
            GUILayout.Label($"Predators: {entityManager.PredatorCount}");
        }

        if (foodManager != null)
        {
            GUILayout.Label($"Food: {foodManager.CurrentFoodCount}");
        }

        GUILayout.EndArea();
    }
}
