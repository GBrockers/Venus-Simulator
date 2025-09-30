using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VenusEnvironmentManager : MonoBehaviour
{
    public static VenusEnvironmentManager Instance;

    // Venus surface gravity is approx. 8.87 m/s² (very close to Earth's 9.81 m/s²)
    public float venusGravity = -8.87f;

    // Surface air density is approximated at ~65 kg/m³, derived from high CO₂ concentration and pressure.
    public float airDensity = 65f; // kg/m³ near surface

    // Wind direction vector can be manipulated to simulate high-altitude Venusian winds
    public Vector3 windDirection = Vector3.zero;

    // === Atmospheric Simulation Parameters ===

    // Venus has an extremely hot surface (~464°C), due to runaway greenhouse effect
    public float surfaceTemperature = 464f;

    // In the upper atmosphere (50–60 km), temperatures are far lower (~50°C)
    public float upperAtmosphereTemperature = 50f;

    // Surface pressure on Venus is ~92 times Earth's pressure (~92 atm)
    public float surfacePressure = 92f; // in atm

    // At higher altitudes, pressure drops significantly (~1 atm around 60 km)
    public float upperAtmospherePressure = 1f;

    // Max altitude modeled for interpolation (cloud layer tops out ~60 km)
    public float maxAtmosphereHeight = 60f;

    // Atmospheric scale height is ~15.9 km on Venus — used for exponential decay
    public float scaleHeight = 15.9f;

    void Awake()
    {
        // Singleton pattern for easy access by other scripts
        Instance = this;
    }

    void FixedUpdate()
    {
        Rigidbody[] allBodies = FindObjectsOfType<Rigidbody>();

        foreach (Rigidbody rb in allBodies)
        {
            // Skip kinematic bodies and inactive objects
            if (rb.isKinematic || !rb.gameObject.activeInHierarchy) continue;

            // Apply Venusian gravity manually
            rb.AddForce(new Vector3(0, venusGravity * rb.mass, 0));

            // === Drag Force Calculation ===
            // Formula: F_d = ½ * ρ * v² * C_d * A
            float Cd = GetDragCoefficient(rb.gameObject);   // Drag coefficient by shape
            float area = GetReferenceArea(rb.gameObject);   // Cross-sectional area
            Vector3 v = rb.velocity - windDirection;        // Relative velocity to wind
            float speed = v.magnitude;

            // Linear drag force applied against motion
            Vector3 dragForce = -0.5f * Cd * airDensity * area * speed * speed * v.normalized;
            rb.AddForce(dragForce);

            // Angular Drag Simulation (simplified) 
            Vector3 w = rb.angularVelocity;
            Vector3 torque = -0.5f * Cd * airDensity * area * w.sqrMagnitude * w.normalized;
            rb.AddTorque(torque);
        }
    }

    // Public Helper Methods 

    public float GetDragCoefficient(GameObject obj)
    {
        // Empirically reasonable values: cubes ~1.05, spheres ~0.47 (from fluid dynamics literature)
        if (obj.name.Contains("Cube")) return 1.05f;
        if (obj.name.Contains("Sphere")) return 0.47f;
        return 1f; // Default fallback
    }

    public float GetReferenceArea(GameObject obj)
    {
        // Simplified cross-sectional areas used for drag force computation
        if (obj.name.Contains("Cube")) return 1f;       // 1 m² placeholder
        if (obj.name.Contains("Sphere")) return 1.48f;  // Based on πr² with r ≈ 0.687 m
        return 1f;
    }

    public float GetTemperatureAtAltitude(float altitude)
    {
        // Linear interpolation between surface and upper atmosphere temp
        // Venus temp drops with altitude (dry adiaabatic lapse rate simplified)
        return Mathf.Lerp(surfaceTemperature, upperAtmosphereTemperature, altitude / maxAtmosphereHeight);
    }

    public float GetPressureAtAltitude(float altitude)
    {
        // Barometric formula (exponential decay): P = P₀ * e^(-h/H)
        // Standard physics model for planetary atmospheres
        return surfacePressure * Mathf.Exp(-altitude / scaleHeight);
    }
}
