using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Controls the chemical degradation reactions (oxidation and sulfidation) of elemental objects
// in Venus-like environmental conditions. Integrity is reduced based on cumulative degradation.

public class ElementReactionController : MonoBehaviour
{
    // Enum to identify the simulated elements
    public enum ElementType { Iron, Copper, Aluminum }
    public ElementType elementType;

    // Current chemical and physical statess
    public float integrity = 100f;
    public float oxidation = 0f;
    public float sulfidation = 0f;

    private float reactionMultiplier = 1f; // A time scale factor from VenusTimeManager

    private Rigidbody rb;
    private float currentWindForce = 0f;
    private bool isRolling = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Sync simulation with accelerated Venus time
        if (VenusTimeManager.Instance != null)
            reactionMultiplier = VenusTimeManager.Instance.GetCurrentTimeMultiplier();

        // Baseline reaction rates based on empirical corrosion literature (simplified)
        float oxidationRate = 0f;
        float sulfidationRate = 0f;

        switch (elementType)
        {
            case ElementType.Iron:
                oxidationRate = 0.025f;     // Iron rusts readily, especially in heat and pressure
                sulfidationRate = 0.02f;
                break;
            case ElementType.Copper:
                oxidationRate = 0.01f;      // Copper forms patina, moderate corrosion
                sulfidationRate = 0.03f;
                break;
            case ElementType.Aluminum:
                oxidationRate = 0.005f;     // Aluminum forms oxide barrier, slower degradation
                sulfidationRate = 0.015f;
                break;
        }

        // Sample environment at current altitude
        float altitude = transform.position.y;
        float temp = VenusEnvironmentManager.Instance.GetTemperatureAtAltitude(altitude);
        float pressure = VenusEnvironmentManager.Instance.GetPressureAtAltitude(altitude);

        // Reaction acceleration:
        // +0.5% reaction rate per °C over 464°C baseline (surface temp)
        // +1% reaction rate per atm over 92 atm (average Venusian surface pressure)
        float temperatureFactor = 1 + (temp - 464f) * 0.005f;
        float pressureFactor = 1 + (pressure - 92f) * 0.01f;

        float adjustedOxRate = oxidationRate * temperatureFactor * pressureFactor;
        float adjustedSulRate = sulfidationRate * temperatureFactor * pressureFactor;

        // Accumulate degradation over time, adjusted by simulation time multiplier
        oxidation += adjustedOxRate * reactionMultiplier * Time.deltaTime;
        sulfidation += adjustedSulRate * reactionMultiplier * Time.deltaTime;

        // Total degradation is the average of both chemical reactions
        float totalDegradation = (oxidation + sulfidation) * 0.5f;

        // Clamp integrity between 0–100%
        integrity = Mathf.Clamp(100f - totalDegradation, 0f, 100f);

        // Estimate drag force from wind (used for UI display only)
        if (rb != null && VenusEnvironmentManager.Instance != null)
        {
            Vector3 relativeWind = rb.velocity - VenusEnvironmentManager.Instance.windDirection;
            float dragCoeff = VenusEnvironmentManager.Instance.GetDragCoefficient(gameObject);
            float area = VenusEnvironmentManager.Instance.GetReferenceArea(gameObject);
            float speed = relativeWind.magnitude;

            // Standard drag force: F = 0.5 * Cd * ρ * A * v²
            currentWindForce = 0.5f * dragCoeff * VenusEnvironmentManager.Instance.airDensity * area * speed * speed;
        }

        // Determine whether the object is rolling (for UI/analysis)
        isRolling = rb != null && rb.velocity.magnitude > 0.05f && rb.angularVelocity.magnitude > 0.1f;
    }

    // Expose stats for UI or logger
    public float GetIntegrity() => integrity;
    public float GetOxidation() => oxidation;
    public float GetSulfidation() => sulfidation;

    public bool TryGetWindForce(out float force)
    {
        force = currentWindForce;
        return true;
    }

    public string GetFrictionMode()
    {
        return isRolling ? "Rolling" : "Static";
    }
}
