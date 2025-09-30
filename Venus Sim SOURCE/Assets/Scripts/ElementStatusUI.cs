using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ElementStatusUI : MonoBehaviour
{
    public ElementReactionController targetElement; // Reference to the chemical/physical simulation logic for the object

    // UI fields for key chemical reaction parameters
    public TMP_Text nameText;
    public TMP_Text integrityText;
    public TMP_Text oxidationText;
    public TMP_Text sulfidationText;

    // UI fields for additional physical/motion dynamics - adds realism
    public TMP_Text velocityText;
    public TMP_Text motionStatusText;
    public TMP_Text windForceText;
    public TMP_Text frictionModeText;

    void Update()
    {
        if (targetElement == null) return; // Skips if no target object is assigned

        // === Chemical Status Section ===
        nameText.text = targetElement.elementType.ToString(); // Shows current material
        integrityText.text = $"Integrity: {targetElement.GetIntegrity():F1}%"; // Degradation %
        oxidationText.text = $"Oxidation: {targetElement.GetOxidation():F2}"; // Oxidation level
        sulfidationText.text = $"Sulfidation: {targetElement.GetSulfidation():F2}"; // Sulfidation level

        // === Physics & Motion Section ===
        Rigidbody rb = targetElement.GetComponent<Rigidbody>();
        if (rb != null)
        {
            float speed = rb.velocity.magnitude;
            velocityText.text = $"Speed: {speed:F2} m/s"; // Instantaneous speed in simulation
            motionStatusText.text = speed > 0.05f ? "Motion: Moving" : "Motion: Stationary"; // Status message
        }

        // === Atmospheric Drag / Wind Interaction ===
        if (targetElement.TryGetWindForce(out float windForce))
            windForceText.text = $"Wind Force: {windForce:F1} N"; // From our custom calculation
        else
            windForceText.text = "Wind Force: --"; // Default if is unavailable

        // === Contact Friction State ===
        frictionModeText.text = $"Friction: {targetElement.GetFrictionMode()}"; // Rolling vs. Static contact (determined by velocity/angularVelocity)
    }

    // Used when switching between elements in the Object Viewer system
    public void SetTarget(ElementReactionController newTarget)
    {
        targetElement = newTarget;
    }
}
