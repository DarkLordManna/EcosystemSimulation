using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Modes")]
    public CameraMode currentMode = CameraMode.Free;

    [Header("Free Camera Settings")]
    public float moveSpeed = 10f;
    public float fastSpeedMultiplier = 3f;
    public float mouseSensitivity = 2f;
    public float maxYAngle = 80f;

    [Header("Creature Camera Settings")]
    public float followDistance = 5f;
    public float followHeight = 2f;
    public float lookHeightOffset = 1.5f;
    public float orbitSpeed = 100f;
    public float verticalSpeed = 2f;
    public float minHeight = 1f;
    public float maxHeight = 8f;
    public float smoothSpeed = 10f;

    [Header("Crosshair Settings")]
    public float raycastDistance = 75f;
    public LayerMask creatureLayer;

    [Header("HUD Settings")]
    public float hudVisibilityRange = 7f;

    private float yaw;
    private float pitch;
    private Creature targetCreature;
    private Creature hoveredCreature;

    private float orbitAngle = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
        // Initialize rotation from current camera orientation
        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = euler.x;
    }

    private void Update()
    {
        HandleModeSwitch();
        HandleCrosshairDetection();

        if (currentMode == CameraMode.Free)
        {
            HandleFreeCamera();
        }
        else if (currentMode == CameraMode.Creature)
        {
            HandleCreatureCamera();
        }

        HandleCursorToggle();
    }

    private void HandleModeSwitch()
    {
        // Switch to Creature Camera (P key)
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (currentMode == CameraMode.Free && hoveredCreature != null)
            {
                // Switch to creature mode with hovered creature
                SwitchToCreatureMode(hoveredCreature);
            }
            else if (currentMode == CameraMode.Creature && hoveredCreature != null)
            {
                // Switch to different creature
                SwitchToCreatureMode(hoveredCreature);
            }
        }

        // Switch to Free Camera (O key)
        if (Input.GetKeyDown(KeyCode.O))
        {
            SwitchToFreeMode();
        }
    }

    private void HandleCrosshairDetection()
    {
        // Raycast from screen center
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        hoveredCreature = null;

        if (Physics.Raycast(ray, out hit, raycastDistance))
        {
            Creature creature = hit.collider.GetComponent<Creature>();
            if (creature != null)
            {
                hoveredCreature = creature;
            }
        }
    }

    private void SwitchToCreatureMode(Creature creature)
    {
        currentMode = CameraMode.Creature;
        targetCreature = creature;

        // Initialize orbit angle based on current camera position relative to creature
        if (creature != null)
        {
            Vector3 directionToCamera = transform.position - creature.transform.position;
            directionToCamera.y = 0f;
            orbitAngle = Mathf.Atan2(directionToCamera.x, directionToCamera.z) * Mathf.Rad2Deg;
        }

        // Force show target creature's HUD
        UpdateCreatureHUDs();

        Debug.Log($"Following creature at age {creature.age:F1}s");
    }

    private void SwitchToFreeMode()
    {
        currentMode = CameraMode.Free;
        targetCreature = null;

        // Reset HUD visibility to global toggle state
        UpdateCreatureHUDs();

        Debug.Log("Switched to Free Camera");
    }

    private void HandleFreeCamera()
    {
        // Mouse Look
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * 100f * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * 100f * Time.deltaTime;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -maxYAngle, maxYAngle);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);

        // Movement
        float speed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift))
            speed *= fastSpeedMultiplier;

        Vector3 direction = new Vector3(
            Input.GetAxis("Horizontal"),
            Input.GetKey(KeyCode.E) ? 1f : Input.GetKey(KeyCode.Q) ? -1f : 0f,
            Input.GetAxis("Vertical")
        );

        transform.Translate(direction * speed * Time.deltaTime, Space.Self);
    }

    private void HandleCreatureCamera()
    {
        if (targetCreature == null)
        {
            // Creature died or was destroyed, switch back to free camera
            SwitchToFreeMode();
            return;
        }

        // Mouse orbit control (horizontal)
        float mouseX = Input.GetAxis("Mouse X") * orbitSpeed * Time.deltaTime;
        orbitAngle += mouseX;

        // Vertical height control with mouse Y
        float mouseY = Input.GetAxis("Mouse Y") * verticalSpeed * Time.deltaTime;
        followHeight -= mouseY; // Inverted so moving mouse up raises camera
        followHeight = Mathf.Clamp(followHeight, minHeight, maxHeight);

        // Calculate desired camera position
        Vector3 creaturePos = targetCreature.transform.position;
        
        float angleRad = orbitAngle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(
            Mathf.Sin(angleRad) * followDistance,
            followHeight,
            Mathf.Cos(angleRad) * followDistance
        );

        Vector3 desiredPosition = creaturePos + offset;

        // Smooth camera movement
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        // Look at creature's head (adjustable height)
        Vector3 lookTarget = creaturePos + Vector3.up * lookHeightOffset;
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            smoothSpeed * Time.deltaTime
        );

        // Update HUDs based on distance
        UpdateCreatureHUDs();
    }

    private void UpdateCreatureHUDs()
    {
        // Only manage HUDs if the global toggle is ON
        if (!CreatureHUDToggle.Visible) return;

        Creature[] allCreatures = FindObjectsOfType<Creature>();

        foreach (Creature creature in allCreatures)
        {
            if (creature.transform.childCount == 0) continue;

            // Find the HUD (it's a child of the creature)
            Transform hudTransform = creature.transform.Find("HUDCreature(Clone)");
            if (hudTransform == null)
            {
                // Try finding any child with CreatureHUD component
                CreatureHUD hud = creature.GetComponentInChildren<CreatureHUD>(true);
                if (hud != null)
                    hudTransform = hud.transform;
            }

            if (hudTransform == null) continue;

            if (currentMode == CameraMode.Creature)
            {
                // Show HUDs for creatures within range
                float distance = Vector3.Distance(transform.position, creature.transform.position);
                hudTransform.gameObject.SetActive(distance <= hudVisibilityRange);
            }
            else
            {
                // In free mode, respect the global toggle
                hudTransform.gameObject.SetActive(CreatureHUDToggle.Visible);
            }
        }
    }

    private void HandleCursorToggle()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool locked = Cursor.lockState == CursorLockMode.None;
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }

    private void OnGUI()
    {
        DrawCrosshair();
        DrawModeInfo();
    }

    private void DrawCrosshair()
    {
        float size = 10f;
        float thickness = 2f;
        
        float centerX = Screen.width / 2f;
        float centerY = Screen.height / 2f;

        // Change color based on whether we're hovering a creature
        Color crosshairColor = hoveredCreature != null ? Color.green : Color.white;
        
        // Draw crosshair lines
        DrawLine(new Vector2(centerX - size, centerY), new Vector2(centerX + size, centerY), crosshairColor, thickness);
        DrawLine(new Vector2(centerX, centerY - size), new Vector2(centerX, centerY + size), crosshairColor, thickness);

        // Draw creature info if hovering
        if (hoveredCreature != null)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 14;
            style.normal.textColor = Color.green;
            style.alignment = TextAnchor.MiddleCenter;

            string info = $"{(hoveredCreature.species == SpeciesType.Predator ? "Predator" : "Herbivore")} - Age: {hoveredCreature.age:F1}s\nPress P to follow";
            
            GUI.Label(new Rect(centerX - 100, centerY + 20, 200, 40), info, style);
        }
    }

    private void DrawLine(Vector2 start, Vector2 end, Color color, float thickness)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();

        Vector2 direction = end - start;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        GUIUtility.RotateAroundPivot(angle, start);
        GUI.DrawTexture(new Rect(start.x, start.y, direction.magnitude, thickness), texture);
        GUIUtility.RotateAroundPivot(-angle, start);
    }

    private void DrawModeInfo()
    {
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 12;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.UpperLeft;

        string modeText = currentMode == CameraMode.Free ? "FREE CAMERA (O)" : $"CREATURE CAMERA (P)\nFollowing: {targetCreature.species}";
        string controls = currentMode == CameraMode.Free 
            ? "WASD: Move | QE: Up/Down | Shift: Fast | P: Follow Creature" 
            : "Mouse: Orbit | P: Switch Creature | O: Free Camera";

        string fullText = $"{modeText}\n{controls}";

        GUI.Box(new Rect(10, Screen.height - 70, 400, 60), fullText, style);
    }

    public enum CameraMode
    {
        Free,
        Creature
    }
}