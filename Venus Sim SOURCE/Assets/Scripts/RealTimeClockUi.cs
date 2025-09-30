using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RealTimeClockUI : MonoBehaviour
{
    private float realTimeElapsed = 0f;            // Tracks total real-world time since simulation started
    public TMP_Text timeDisplay;                   // UI text element to show elapsed time

    void Update()
    {
        realTimeElapsed += Time.deltaTime;         // Time.deltaTime adds real-time seconds per frame

        // Format real time into minutes and seconds
        int minutes = Mathf.FloorToInt(realTimeElapsed / 60f);
        int seconds = Mathf.FloorToInt(realTimeElapsed % 60f);

        // Display formatted time
        timeDisplay.text = $"Real Time Elapsed:\n{minutes:D2}m {seconds:D2}s";
    }
}
