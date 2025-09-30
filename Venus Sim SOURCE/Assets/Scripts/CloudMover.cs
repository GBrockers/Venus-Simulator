using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Controls the looping motion of spherical cloud chunks across the Venusian sky.
// These clouds visually represent high-altitude haze and simulate strong wind flow.
public class CloudMover : MonoBehaviour
{
    [Header("Movement Settings")]

    // Speed of the cloud movement in units per second
    public float speed = 10f;

    // Direction of travel (typically left along X axis)
    public Vector3 moveDirection = Vector3.left;

    [Header("Reset Settings")]

    // X threshold where the cloud resets its position
    public float resetTriggerX = 0f;

    // X position to which the cloud jumps after reset
    public float resetTargetX = 958f;

    private Vector3 currentPosition;

    void Update()
    {
        // Continuously move the cloud in the specified direction
        transform.Translate(moveDirection.normalized * speed * Time.deltaTime, Space.World);

        // Tracks our position to determine reset logic
        currentPosition = transform.position;

        // If the clouds moves beyond the trigger point, snap it back to the far end
        if (currentPosition.x <= resetTriggerX)
        {
            transform.position = new Vector3(resetTargetX, currentPosition.y, currentPosition.z);
        }
    }
}
