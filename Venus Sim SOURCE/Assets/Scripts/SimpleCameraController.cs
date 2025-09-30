using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SimpleCameraController : MonoBehaviour
{
    public float moveSpeed = 10f;     // Controls how fast the camera moves using keyboard input
    public float lookSpeed = 2f;      // Controls mouse sensitivity for looking around

    private float rotationX = 0f;     // Stores cumulative mouse movement in X axis (yaw)
    private float rotationY = 0f;     // Stores cumulative mouse movement in Y axis (pitch)

    void Start()
    {
        // Lock cursor for better mouse control while navigating simulation space
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Mouse input to rotate camera
        rotationX += Input.GetAxis("Mouse X") * lookSpeed;
        rotationY -= Input.GetAxis("Mouse Y") * lookSpeed;
        rotationY = Mathf.Clamp(rotationY, -90f, 90f); // Prevent flipping over vertically
        transform.localRotation = Quaternion.Euler(rotationY, rotationX, 0);

        // Keyboard input to move the camera (WASD)
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        transform.position += move * moveSpeed * Time.deltaTime;
    }
}
