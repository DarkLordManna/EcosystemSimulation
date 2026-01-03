using UnityEngine;
using System.Collections.Generic;

public class CreatureHUDToggle : MonoBehaviour
{
    public static bool Visible = false;
    public KeyCode toggleKey = KeyCode.H;

    // Static list to track all HUDs efficiently
    private static List<CreatureHUD> allHUDs = new List<CreatureHUD>();

    // Register a HUD when it's created
    public static void RegisterHUD(CreatureHUD hud)
    {
        if (!allHUDs.Contains(hud))
        {
            allHUDs.Add(hud);
            hud.gameObject.SetActive(Visible);
        }
    }

    // Unregister when destroyed
    public static void UnregisterHUD(CreatureHUD hud)
    {
        allHUDs.Remove(hud);
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            Visible = !Visible;
            UpdateAllHUDs();
        }
    }

    private void UpdateAllHUDs()
    {
        // Clean up any null references first
        allHUDs.RemoveAll(hud => hud == null);

        // Toggle all registered HUDs
        foreach (var hud in allHUDs)
        {
            if (hud != null)
                hud.gameObject.SetActive(Visible);
        }

        Debug.Log($"HUD Toggle: {(Visible ? "ON" : "OFF")} - Updated {allHUDs.Count} HUDs");
    }
}