using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(ElementReactionController))] // Ensures this script only works on objects with a chemical reaction component
public class ElementVisualParticles : MonoBehaviour
{
    public ParticleSystem visualEffect;             // Normal degradation particles
    public ParticleSystem disintegrationEffect;     // Thick black smoke at 0% integrity

    private ElementReactionController reaction;
    private ParticleSystem.EmissionModule emission;
    private ParticleSystem.MainModule main;

    public float maxEmissionRate = 30f; // At 100% degradation

    private bool disintegrated = false;

    void Start()
    {
        reaction = GetComponent<ElementReactionController>();

        // Fallback: auto-assign effect from children if not linked
        if (visualEffect == null)
            visualEffect = GetComponentInChildren<ParticleSystem>();

        // Prepare particle emission control handles
        if (visualEffect != null)
        {
            emission = visualEffect.emission;
            main = visualEffect.main;
        }

        // Black smoke effect starts disabled
        if (disintegrationEffect != null)
            disintegrationEffect.Stop();
    }

    void Update()
    {
        if (reaction == null) return;

        //  1. Trigger terminal effect at 0% integrity 
        if (!disintegrated && reaction.GetIntegrity() <= 0f)
        {
            disintegrated = true;

            // Stop normal degradation particles
            if (visualEffect != null) visualEffect.Stop();

            // Play thick black smoke for breakdown
            if (disintegrationEffect != null)
            {
                disintegrationEffect.Play();
                Debug.Log($"[{name}] Disintegrated. Playing black smoke.");
            }

            return;
        }

        // Stop if object has disintegrated or no effect is assigned
        if (visualEffect == null || disintegrated) return;

        // 2. Calculate chemical effects 
        float oxidation = Mathf.Clamp01(reaction.GetOxidation() / 100f);
        float sulfidation = Mathf.Clamp01(reaction.GetSulfidation() / 100f);
        float decay = Mathf.Clamp01(1f - reaction.GetIntegrity() / 100f);

        // 3. Visual emission logic 
        // Combine normalized values to determine particle intensity.
        // The division by 3 is an averaging method for visual balance.
        float intensity = Mathf.Clamp01((oxidation + sulfidation + decay) / 3f);

        // Scale particle emission rate based on chemical severity
        emission.rateOverTime = intensity * maxEmissionRate;

        // 4. Dynamic particle coloring 
        // Red for oxidation (e.g., rust), black for sulfidation (e.g., tarnish),
        // gray for total decay—based on chemical research and visual interpretation.
        Color baseColor = Color.Lerp(Color.clear, Color.red, oxidation);       // Red haze for rust
        baseColor = Color.Lerp(baseColor, Color.black, sulfidation);          // Black for sulfide
        baseColor = Color.Lerp(baseColor, Color.gray, decay);                 // Gray for neutral decay

        main.startColor = new ParticleSystem.MinMaxGradient(baseColor); // Apply final blended color to particles
    }
}
