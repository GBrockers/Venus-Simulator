using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VenusTimeManager : MonoBehaviour
{
    public static VenusTimeManager Instance; //  Singleton instance pattern for global access

    [Header("Sky Color Settings")]
    public Camera mainCamera;
    public Color dayColor = new Color(0.8f, 0.6f, 0.1f);       // Yellow-orange sky based on Venus' dense atmosphere
    public Color nightColor = new Color(0.05f, 0.03f, 0.02f);   // Dim and dark tone reflecting low visibility at night

    [Header("Additional Time UI")]
    public TMP_Text venusTimeText;
    public TMP_Text earthEquivalentTimeText;
    public TMP_Text dayNightIndicator;
    public TMP_Text temperatureText;

    [Header("Time Settings")]
    public float venusSolarDayInEarthHours = 2802f; // One solar day on Venus ≈ 116.75 Earth days
    public float timeSpeedMultiplier = 1f;
    public float baseSecondsPerVenusHour = 60f;     // Controls real-time to Venus time scaling (adjustable for testing)

    [Header("Sun Settings")]
    public Light sunLight;
    public float fullRotationDegrees = 360f;        // One full cycle = 360°

    [Header("UI References")]
    public TMP_Text simulationClock;
    public Button speedUpButton;
    public Button slowDownButton;

    private float currentVenusTimeHours = 0f;
    private int venusDayCounter = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateClockUI();

        // Add listeners for time manipulation UI buttons
        speedUpButton.onClick.AddListener(SpeedUpTime);
        slowDownButton.onClick.AddListener(SlowDownTime);
    }

    void Update()
    {
        // Simulates passage of time based on multiplier and scaling settings
        float venusHoursPerSecond = 24f / baseSecondsPerVenusHour;
        currentVenusTimeHours += Time.deltaTime * timeSpeedMultiplier * venusHoursPerSecond;

        // Reset day counter every full Venus solar day
        if (currentVenusTimeHours >= venusSolarDayInEarthHours)
        {
            currentVenusTimeHours -= venusSolarDayInEarthHours;
            venusDayCounter++;
        }

        // Update sun angle to visually simulate Venus' slow rotation
        float sunAngle = (currentVenusTimeHours / venusSolarDayInEarthHours) * fullRotationDegrees;
        sunLight.transform.rotation = Quaternion.Euler(new Vector3(sunAngle, 0f, 0f));

        UpdateClockUI();

        // Keyboard shortcuts for adjusting simulation speed
        if (Input.GetKeyDown(KeyCode.RightArrow)) SpeedUpTime();
        if (Input.GetKeyDown(KeyCode.LeftArrow)) SlowDownTime();

        // Simulate Venus' sky tone shifting using cosine phase to reflect solar day rhythm
        if (mainCamera != null)
        {
            float phase = Mathf.Cos((currentVenusTimeHours / venusSolarDayInEarthHours) * Mathf.PI * 2f) * 0.5f + 0.5f;
            float smoothPhase = Mathf.SmoothStep(0f, 1f, phase);
            mainCamera.backgroundColor = Color.Lerp(nightColor, dayColor, smoothPhase);
        }
    }

    public void SpeedUpTime()
    {
        timeSpeedMultiplier *= 2f;
        if (timeSpeedMultiplier > 1024f) timeSpeedMultiplier = 1024f;
    }

    public void SlowDownTime()
    {
        timeSpeedMultiplier /= 2f;
        if (timeSpeedMultiplier < 0.25f) timeSpeedMultiplier = 0.25f;
    }

    private void UpdateClockUI()
    {
        float simHours = currentVenusTimeHours % 24f;
        int displayHours = Mathf.FloorToInt(simHours);
        int displayMinutes = Mathf.FloorToInt((simHours - displayHours) * 60f);

        // Show simulated time in Venus hours (scaled from real-time)
        if (simulationClock != null)
        {
            simulationClock.text = $"Venus Time: {displayHours:D2}:{displayMinutes:D2} (VD)\nSpeed: {timeSpeedMultiplier}x";
        }

        // Convert simulation hours to Earth-equivalent time
        float earthHoursElapsed = currentVenusTimeHours;
        int earthDays = Mathf.FloorToInt(earthHoursElapsed / 24f);
        int earthHours = Mathf.FloorToInt(earthHoursElapsed % 24f);

        if (earthEquivalentTimeText != null)
        {
            earthEquivalentTimeText.text = $"Earth Time Equivalent: {earthDays}d {earthHours}h";
        }

        // Update visual indicator of day progression as a percentage
        float dayPercent = (currentVenusTimeHours / venusSolarDayInEarthHours) * 100f;
        if (venusTimeText != null)
        {
            venusTimeText.text = $"Venus Day Progress: {dayPercent:F1}%\nSolar Days Completed: {venusDayCounter}\n(1 Solar Day = 116.75 Earth Days)";
        }

        // Simulate Venus day-night phase based on cosine curve (matches orbital sync)
        float rawPhase = Mathf.Cos((currentVenusTimeHours / venusSolarDayInEarthHours) * Mathf.PI * 2f);
        string phase = rawPhase > 0.2f ? "Day" : rawPhase < -0.2f ? "Night" : "Twilight";

        if (dayNightIndicator != null)
        {
            dayNightIndicator.text = $"Venus Phase: {phase}\n(Sidereal Rotation = 243 Earth Days)";
        }

        // Show surface temperature fluctuations in the atmosphere with sinusoidal approximation
        if (temperatureText != null)
        {
            float currentTemp = CalculateSurfaceTemperature();
            temperatureText.text = $"Surface Temp: {currentTemp:F1}°C";
        }
    }

    // Uses a cosine-based model to simulate temperature variations throughout a Venusian solar day
    private float CalculateSurfaceTemperature()
    {
        float baseTemp = 464f; // Average Venus surface temp from NASA data
        float variation = 5f;  // Small artificial sinusoidal swing for visual feedback

        float phase = Mathf.Cos((currentVenusTimeHours / venusSolarDayInEarthHours) * Mathf.PI * 2f);
        float tempOffset = Mathf.Lerp(-variation, variation, (phase + 1f) / 2f);

        return baseTemp + tempOffset;
    }

    public float GetCurrentTimeMultiplier()
    {
        return timeSpeedMultiplier;
    }

    // Allows data loggers and systems to access elapsed time in days (for data output)
    public float GetTotalVenusTimeDays()
    {
        return currentVenusTimeHours / 24f; // Simulation assumes 24h = 1 Venus day unit in UI logic
    }

    public float GetSimulatedHours()
    {
        return venusDayCounter * venusSolarDayInEarthHours + currentVenusTimeHours;
    }
}

