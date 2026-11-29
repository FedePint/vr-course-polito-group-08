using System.Collections.Generic;
using UnityEngine;

public class FlameFlicker : MonoBehaviour
{
    [Header("Emissive Flicker Settings")]
    [SerializeField] private Color emissionColor = new Color(1f, 0.45f, 0.1f, 1f);
    [SerializeField] private float minIntensity = 0.6f;
    [SerializeField] private float maxIntensity = 2.2f;
    [SerializeField] private float speed = 6f;

    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private readonly List<Material> flameMaterials = new List<Material>();
    private float seed;

    void Start()
    {
        seed = Random.Range(0f, 100f);

        foreach (Renderer rend in GetComponentsInChildren<Renderer>())
        {
            foreach (Material mat in rend.materials)
            {
                if (mat == null) continue;
                mat.EnableKeyword("_EMISSION");
                flameMaterials.Add(mat);
            }
        }
    }

    void Update()
    {
        float t = Time.time * speed + seed;

        // Perlin noise morbido (0..1) per far variare la luminosità senza scatti
        float n1 = Mathf.PerlinNoise(t, seed);
        float n2 = Mathf.PerlinNoise(t * 2.3f, seed + 17.3f);
        float noise = Mathf.Clamp01(n1 * 0.7f + n2 * 0.3f);

        float intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        Color finalColor = emissionColor * intensity;

        for (int i = 0; i < flameMaterials.Count; i++)
        {
            flameMaterials[i].SetColor(EmissionColorId, finalColor);
        }
    }
}
