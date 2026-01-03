using UnityEngine;

public class SimulationDebugHUD : MonoBehaviour
{
    // private EntityManager entityManager;
    // private FoodManager foodManager;

    // private void Start()
    // {
    //     entityManager = FindObjectOfType<EntityManager>();
    //     foodManager = FindObjectOfType<FoodManager>();
    // }

    // private void OnGUI()
    // {
    //     if (DebugSettings.Instance == null) return;
    //     if (!DebugSettings.Instance.debugEnabled) return;

    //     GUILayout.BeginArea(new Rect(10, 120, 300, 200), GUI.skin.box);
    //     GUILayout.Label("DEBUG HUD");
    //     GUILayout.Label($"Time Scale: {Time.timeScale:F2}");

    //     if (entityManager != null)
    //         GUILayout.Label($"Creatures: {entityManager.CurrentPopulation}");

    //     if (foodManager != null)
    //         GUILayout.Label($"Food: {foodManager.Foods.Count}");
    //     GUILayout.EndArea();
    // }
}
