using UnityEngine;
using UnityEngine.UI;

// Optional: Use this if you prefer a UI-based crosshair instead of OnGUI
public class CrosshairUI : MonoBehaviour
{
    [Header("Crosshair Lines")]
    public Image topLine;
    public Image bottomLine;
    public Image leftLine;
    public Image rightLine;

    [Header("Colors")]
    public Color normalColor = Color.white;
    public Color hoverColor = Color.green;

    private CameraController cameraController;

    private void Start()
    {
        cameraController = Camera.main.GetComponent<CameraController>();
    }

    private void Update()
    {
        if (cameraController == null) return;

        // Change color based on hover state (you'd need to expose hoveredCreature)
        Color currentColor = normalColor;
        
        if (topLine) topLine.color = currentColor;
        if (bottomLine) bottomLine.color = currentColor;
        if (leftLine) leftLine.color = currentColor;
        if (rightLine) rightLine.color = currentColor;
    }
}