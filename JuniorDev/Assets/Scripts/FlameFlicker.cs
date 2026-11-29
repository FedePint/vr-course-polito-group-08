using UnityEngine;

public class FlameFlicker : MonoBehaviour
{
    [Header("Emissive Flicker")]
    [SerializeField] private float minGain = 0.72f;
    [SerializeField] private float maxGain = 1.45f;
    [SerializeField] private float flickerSpeed = 7.5f;

    [Header("Fallback URP/Lit Color (if not using TorchFlame shader)")]
    [SerializeField] private Color fallbackEmissionColor = new Color(1f, 0.45f, 0.1f, 1f);

    private static readonly int EmissionGainId = Shader.PropertyToID("_EmissionGain");
    private static readonly int SeedId = Shader.PropertyToID("_Seed");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private Renderer[] flameRenderers;
    private MaterialPropertyBlock propBlock;
    private float seed;

    void Awake()
    {
        seed = Random.Range(0f, 100f);
        flameRenderers = GetComponentsInChildren<Renderer>();
        propBlock = new MaterialPropertyBlock();

        ApplyProperties(1f);
    }

    void Update()
    {
        float t = Time.time * flickerSpeed + seed;

        // Doppio Perlin noise (respiro lento + crepitio rapido della torcia)
        float slow = Mathf.PerlinNoise(t * 0.6f, seed);
        float fast = Mathf.PerlinNoise(t * 1.9f, seed + 23.7f);
        float noise = Mathf.Clamp01(slow * 0.55f + fast * 0.45f);

        float gain = Mathf.Lerp(minGain, maxGain, noise);
        ApplyProperties(gain);
    }

    private void ApplyProperties(float gain)
    {
        if (flameRenderers == null) return;
        Color litEmission = fallbackEmissionColor * gain;

        for (int i = 0; i < flameRenderers.Length; i++)
        {
            Renderer r = flameRenderers[i];
            if (r == null) continue;

            r.GetPropertyBlock(propBlock);
            propBlock.SetFloat(EmissionGainId, gain);
            propBlock.SetFloat(SeedId, seed);
            propBlock.SetColor(EmissionColorId, litEmission);
            r.SetPropertyBlock(propBlock);
        }
    }
}
