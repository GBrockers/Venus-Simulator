using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VenusFogController : MonoBehaviour
{
    [Range(0f, 1f)]
    public float fogStrength = 0.5f; // 0 = invisible, 1 = full strength

    // Material used to simulate atmospheric fog effects
    public Material fogMaterial;

    void Update()
    {
        if (fogMaterial != null)
        {
            // Adjust the alpha channel (transparency) of the fog material
            Color c = fogMaterial.color;
            c.a = fogStrength; // α-channel controls visibility: higher alpha = denser fog
            fogMaterial.color = c;
        }
    }
}
