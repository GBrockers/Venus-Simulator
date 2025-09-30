using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Renderer))] // Ensures this component only works on objects with a Renderer
public class ElementVisualController : MonoBehaviour
{
    private Renderer rend; // Renderer used to apply visual appearance
    private ElementReactionController reaction; // Reference to degradation logic
    private Material dynamicMat; // A cloned instance of the material to avoid modifying shared materials

    [Header("Visual Response Colors")]
    public Color baseColor = Color.white; // Cleasn material base color (neutral)
    public Color oxidationColor = new Color(0.8f, 0.3f, 0.1f); // Rust/red tint simulating oxidized metal (Fe₂O₃)
    public Color sulfidationColor = Color.black; // Sulfide accumulation typically causes blackening (e.g., FeS)
    public Color degradedColor = Color.gray; // General visual indicator for structural breakdown

    void Start()
    {
        rend = GetComponent<Renderer>();
        reaction = GetComponent<ElementReactionController>();

        // Clones the material at runtime so each object can visually degrade independently
        dynamicMat = new Material(rend.material);
        rend.material = dynamicMat;

        // Set initial appearance
        dynamicMat.SetColor("_Color", baseColor);
    }

    void Update()
    {
        if (reaction == null || dynamicMat == null) return;

        // Normalises the chemical values (0–1) to use for blending
        float ox = Mathf.Clamp01(reaction.GetOxidation() / 100f);
        float sulf = Mathf.Clamp01(reaction.GetSulfidation() / 100f);
        float integrityDecay = Mathf.Clamp01(1f - reaction.GetIntegrity() / 100f);

        // Scientific Reasoning Behind Visual Mapping !!!
        // Oxidation turns copper green (patina) or iron red/brown (rust), simulated by a reddish blend
        // Sulfidation forms dark coatings (like tarnish), so we blend toward black
        // Integrity drop implies general decay, so blend toward gray
        // This simulates observed behavior under Venus-like acidic and high-pressure conditions

        // Step 1: blend from base to oxidation tint
        Color reactionBlend = Color.Lerp(baseColor, oxidationColor, ox);
        // Step 2: further blend with sulfidation
        reactionBlend = Color.Lerp(reactionBlend, sulfidationColor, sulf);
        // Step 3: finally blend with degradation overlay
        Color finalColor = Color.Lerp(reactionBlend, degradedColor, integrityDecay);

        // Apply to material’s primary color
        dynamicMat.SetColor("_Color", finalColor);

        // Disable emission for realism: no glow or fake lighting
        dynamicMat.DisableKeyword("_EMISSION");
        dynamicMat.SetColor("_EmissionColor", Color.black);
    }
}
