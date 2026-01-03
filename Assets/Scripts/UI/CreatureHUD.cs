using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CreatureHUD : MonoBehaviour
{
    [Header("Bars (Optional - use either bars OR icons)")]
    public Image healthFill;
    public Image hungerFill;

    [Header("Circle Icons (Optional - use either bars OR icons)")]
    public Image healthIcon;
    public Image hungerIcon;

    [Header("Text")]
    public TMP_Text statsText;
    private float updateTimer = 0f;
    private const float updateInterval = 2f; // Update text 10 times per second

    [Header("Colors")]
    public Color healthColor = Color.green;
    public Color hungerColor = Color.yellow;

    private Creature creature;
    private Canvas canvas;

    public void Bind(Creature target)
    {
        creature = target;

        // Setup canvas
        canvas = GetComponentInChildren<Canvas>();
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
        }

        // Set bar colors if using bars
        if (healthFill != null) healthFill.color = healthColor;
        if (hungerFill != null) hungerFill.color = hungerColor;

        // Set icon colors if using icons
        if (healthIcon != null)
        {
            healthIcon.color = healthColor;
            healthIcon.type = Image.Type.Filled;
            healthIcon.fillMethod = Image.FillMethod.Radial360;
            healthIcon.fillOrigin = (int)Image.Origin360.Bottom;
        }

        if (hungerIcon != null)
        {
            hungerIcon.color = hungerColor;
            hungerIcon.type = Image.Type.Filled;
            hungerIcon.fillMethod = Image.FillMethod.Radial360;
            hungerIcon.fillOrigin = (int)Image.Origin360.Bottom;
        }

        // Register with the toggle system
        CreatureHUDToggle.RegisterHUD(this);
    }

    private void OnDestroy()
    {
        // Unregister when destroyed
        CreatureHUDToggle.UnregisterHUD(this);
    }

    private void Update()
    {
        if (creature == null) return;

        // Update health bar/icon
        if (healthFill != null) healthFill.fillAmount = creature.Health01;
        if (healthIcon != null) healthIcon.fillAmount = creature.Health01;
        if (hungerFill != null) hungerFill.fillAmount = creature.Hunger01;
        if (hungerIcon != null) hungerIcon.fillAmount = creature.Hunger01;


        // Update text less frequently (saves performance)
        updateTimer += Time.deltaTime;

        if (updateTimer >= updateInterval)
        {
            updateTimer = 0f;

            // Update all text info
            if (statsText != null && creature.genome != null)
            {
                statsText.text =
                    $"Age: {creature.age:F1}s\n" +
                    $"HP: {creature.health:F0}/{creature.stats.maxHealth:F0}\n" +
                    $"Hunger: {creature.hunger:F0}/{creature.stats.maxHunger:F0}\n" +
                    $"\n" +
                    $"<b>Genome:</b>\n" +
                    $"Speed: {creature.genome.speedMultiplier:F2}x\n" +
                    $"HungerEff: {creature.genome.hungerEfficiency:F2}x\n" +
                    $"Attack: {creature.genome.attackMultiplier:F2}x";
            }
        }
    }
}