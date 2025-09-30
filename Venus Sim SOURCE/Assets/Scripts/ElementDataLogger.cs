using TMPro;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

// Logs simulation data for tracked elements to a CSV file on command.
// Used for post-simulation analysis and real-time monitoring of environmental and material changes.
public class ElementDataLogger : MonoBehaviour
{
    // Elements to be monitored and logged
    public List<ElementReactionController> elementsToTrack = new List<ElementReactionController>();

    // UI indicator for live logging toggle
    public TMP_Text loggingStatusText;

    private string filePath;
    private float logInterval = 1f;       // Time (in seconds) between log entries
    private float timer = 0f;
    private float realTimeElapsed = 0f;
    private bool isLogging = false;

    void Start()
    {
        // Sets initial UI state and notify readiness
        if (loggingStatusText != null)
        {
            loggingStatusText.text = "🟢 Logging OFF (Press L to start)";
        }

        Debug.Log("ElementDataLogger ready. Press 'L' to toggle logging.");
    }

    void Update()
    {
        // Toggle logging on/off with 'L' key
        if (Input.GetKeyDown(KeyCode.L))
        {
            isLogging = !isLogging;

            if (isLogging)
            {
                // Generate timestamped filename for logging session
                string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
                filePath = Application.dataPath + $"/ElementLog_{timestamp}.csv";

                // Write header row
                File.WriteAllText(filePath,
                    "RealTime(s),EarthDaysSimulated,VenusSolarDays,Object,Shape,Material,Integrity,Oxidation,Sulfidation,Velocity,Altitude,Temp,Pressure,Drag(N),State\n");

                if (loggingStatusText != null)
                    loggingStatusText.text = "🔴 Logging ON (Press L to stop)";

                Debug.Log("📁 Element logging started.");
            }
            else
            {
                if (loggingStatusText != null)
                    loggingStatusText.text = "🟢 Logging OFF (Press L to start)";

                Debug.Log("🛑 Element logging stopped.");
            }
        }

        // Exits early if logging is disabled
        if (!isLogging) return;

        realTimeElapsed += Time.deltaTime;
        timer += Time.deltaTime;

        // Log on interval
        if (timer >= logInterval)
        {
            LogAll();
            timer = 0f;
        }
    }

    // Gathers and writes data for all tracked elements.
    // Includes physical state, environmental influence, and calculated drag.
    void LogAll()
    {
        float earthDaysSimulated = 0f;
        float venusSolarDays = 0f;

        // Retrieve simulated time from VenusTimeManager
        if (VenusTimeManager.Instance != null)
        {
            float venusHours = VenusTimeManager.Instance.GetSimulatedHours();
            earthDaysSimulated = venusHours / 24f;
            venusSolarDays = earthDaysSimulated / 116.75f;
        }

        foreach (var element in elementsToTrack)
        {
            Rigidbody rb = element.GetComponent<Rigidbody>();
            float velocity = rb.velocity.magnitude;
            float altitude = rb.transform.position.y;

            float temp = VenusEnvironmentManager.Instance.GetTemperatureAtAltitude(altitude);
            float pressure = VenusEnvironmentManager.Instance.GetPressureAtAltitude(altitude);

            // Drag force: Fd = 0.5 * Cd * rho * A * v^2
            float Cd = VenusEnvironmentManager.Instance.GetDragCoefficient(element.gameObject);
            float area = VenusEnvironmentManager.Instance.GetReferenceArea(element.gameObject);
            float airDensity = VenusEnvironmentManager.Instance.airDensity;
            float dragForce = 0.5f * Cd * airDensity * area * velocity * velocity;

            // State of the object based on altitude
            string state = altitude < 2f ? "Surface" : (altitude > 200f ? "Sky" : "Transition");
            string shape = element.name.Contains("Sphere") ? "Sphere" : "Cube";

            // Construct CSV row
            string line = $"{realTimeElapsed:F2},{earthDaysSimulated:F3},{venusSolarDays:F5},{element.name},{shape},{element.elementType}," +
                          $"{element.GetIntegrity():F2},{element.GetOxidation():F2},{element.GetSulfidation():F2}," +
                          $"{velocity:F2},{altitude:F2},{temp:F1},{pressure:F2},{dragForce:F2},{state}";

            // Append to file
            File.AppendAllText(filePath, line + "\n");
        }
    }
}
