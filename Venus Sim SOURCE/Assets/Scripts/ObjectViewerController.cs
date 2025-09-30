using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ObjectViewerController : MonoBehaviour
{
    public static ObjectViewerController Instance; // Singleton for global access

    public Camera cam;
    public TextMeshProUGUI elementInfoText; // Text area to display live object data

    [Header("Lockable Objects")]
    public List<Transform> targets = new List<Transform>(); // List of all lockable simulation objects
    private int currentIndex = 0;

    private bool simulationStarted = false;
    private bool isFreeMode = true;

    private Rigidbody[] allBodies;
    private Transform currentTarget;
    private ElementReactionController currentReaction;

    private SimpleCameraController freeCamScript;
    private Vector3 freeCamPosition;
    private Quaternion freeCamRotation;

    void Awake()
    {
        Instance = this; // Store static reference
    }

    void Start()
    {
        if (cam == null)
        {
            cam = Camera.main; // Automatically use main camera if not assigned
        }

        if (cam == null)
        {
            Debug.LogError("Camera not assigned to ObjectViewerController!");
            enabled = false;
            return;
        }

        // Freeze all physical objects initially
        allBodies = FindObjectsOfType<Rigidbody>();
        foreach (Rigidbody rb in allBodies)
            rb.isKinematic = true;

        freeCamScript = cam.GetComponent<SimpleCameraController>();
        EnterFreeMode();
    }

    void Update()
    {
        // Start simulation physics (gravity, collisions)
        if (Input.GetKeyDown(KeyCode.P))
        {
            simulationStarted = true;
            foreach (Rigidbody rb in allBodies)
                rb.isKinematic = false;
        }

        // Toggle between Free and Object Lock mode
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (isFreeMode)
            {
                freeCamPosition = cam.transform.position;
                freeCamRotation = cam.transform.rotation;
                EnterLockMode();
                LockToCurrentIndex();
            }
            else
            {
                ExitLockMode();
            }
        }

        // Handle object switching and camera lock
        if (!isFreeMode)
        {
            if (Input.GetKeyDown(KeyCode.U))
            {
                currentIndex = (currentIndex + 1) % targets.Count;
                LockToCurrentIndex();
            }

            if (currentTarget != null)
            {
                // Position camera relative to object
                cam.transform.position = currentTarget.position + new Vector3(0, 1.5f, -3f);
                cam.transform.LookAt(currentTarget.position);
                UpdateUI(currentTarget.name);
            }
        }
    }

    void EnterFreeMode()
    {
        isFreeMode = true;
        currentTarget = null;
        freeCamScript.enabled = true;
        elementInfoText.text = "Free Camera Mode\nPress F to lock into object\nPress U to switch objects while locked";
    }

    void EnterLockMode()
    {
        isFreeMode = false;
        freeCamScript.enabled = false;
        elementInfoText.text = "Object Lock Mode\nPress U to switch objects\nPress F to exit";
    }

    void ExitLockMode()
    {
        isFreeMode = true;
        currentTarget = null;
        cam.transform.position = freeCamPosition;
        cam.transform.rotation = freeCamRotation;
        freeCamScript.enabled = true;
        elementInfoText.text = "Returned to Free Mode\nPress F to lock again, U to switch object";
    }

    void LockToCurrentIndex()
    {
        currentTarget = targets[currentIndex];
        currentReaction = currentTarget.GetComponent<ElementReactionController>(); // Attach chemical logic
    }

    void UpdateUI(string objectName)
    {
        string baseInfo = "";

        // Object ID and Static Info 
        // Drag coefficients and densities based on standard fluid dynamics references:
        // Sphere drag ~0.47, Cube drag ~1.05 (from NASA and fluid dynamics handbooks)
        switch (objectName)
        {
            case "Cube_Copper":
                baseInfo = "Locked: Copper (Cu)\nDensity: 8960 kg/m³\nMass: 8960 kg\nShape: Cube\nDrag Coefficient: 1.05";
                break;
            case "Sphere_Copper":
                baseInfo = "Locked: Copper (Cu)\nDensity: 8960 kg/m³\nMass: 8960 kg\nShape: Sphere\nDrag Coefficient: 0.47";
                break;
            case "Cube_Iron":
            case "IronCube":
                baseInfo = "Locked: Iron (Fe)\nDensity: 7870 kg/m³\nMass: 7870 kg\nShape: Cube\nDrag Coefficient: 1.05";
                break;
            case "Sphere_Iron":
                baseInfo = "Locked: Iron (Fe)\nDensity: 7870 kg/m³\nMass: 7870 kg\nShape: Sphere\nDrag Coefficient: 0.47";
                break;
            case "Cube_Aluminum":
                baseInfo = "Locked: Aluminum (Al)\nDensity: 2700 kg/m³\nMass: 2700 kg\nShape: Cube\nDrag Coefficient: 1.05";
                break;
            case "Sphere_Aluminum":
            case "AluminumSphere":
                baseInfo = "Locked: Aluminum (Al)\nDensity: 2700 kg/m³\nMass: 1412 kg\nShape: Sphere\nDrag Coefficient: 0.47";
                break;
        }

        // == Dynamic State ==
        if (currentReaction != null)
        {
            float integrity = currentReaction.GetIntegrity();
            baseInfo += "\n\n--- Live Status ---";

            if (integrity <= 0f)
            {
                // When integrity reaches 0%, display critical failure
                baseInfo += "\n!! SYSTEM FAILURE !!";
                baseInfo += "\nMaterial fully degraded.";
            }
            else
            {
                // Integrity drop reflects corrosion (chemical + thermal)
                baseInfo += $"\nIntegrity: {integrity:F1}%";
                baseInfo += $"\nOxidation: {currentReaction.GetOxidation():F2}";
                baseInfo += $"\nSulfidation: {currentReaction.GetSulfidation():F2}";

                Rigidbody rb = currentTarget.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    float speed = rb.velocity.magnitude;
                    baseInfo += $"\nVelocity: {speed:F2} m/s"; // Linear motion
                }

                // Drag Force = 0.5 * Cd * ρ * A * v² (standard fluid resistance)
                if (currentReaction.TryGetWindForce(out float windForce))
                {
                    baseInfo += $"\nFriction Drag (Air): {windForce:F2} N";
                }

                // Venusian environmental data (temperature, pressure)
                float altitude = currentTarget.position.y;
                float temp = VenusEnvironmentManager.Instance.GetTemperatureAtAltitude(altitude);
                float pressure = VenusEnvironmentManager.Instance.GetPressureAtAltitude(altitude);
                baseInfo += $"\nAltitude: {altitude:F1} m";
                baseInfo += $"\nTemp (At Altitude): {temp:F1}°C";
                baseInfo += $"\nPressure (At Altitude): {pressure:F2} atm";
            }
        }

        // Assign all info to UI text block
        elementInfoText.text = baseInfo;
    }
}


