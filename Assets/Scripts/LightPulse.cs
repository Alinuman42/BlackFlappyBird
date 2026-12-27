
using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class LightPulse : MonoBehaviour
{
    [Header("Intensity Settings")]
    [Min(0f)] public float minIntensity = 0.3f;     // min Yogunluk kismi 
    [Min(0f)] public float maxIntensity = 1.5f;     // max yogunluk Isik yoguunlugu 


    [Header("Animation Settings")]
    [Min(0f)] public float frequency = 0.25f;   // siklik süre direk
    public bool randomPhase = true;

    private Light2D light2D;
    private float phase;

    void Awake()
    {
        light2D = GetComponent<Light2D>();

        phase = randomPhase
            ? Random.Range(0f, Mathf.PI * 2f)
            : 0f;
    }

    void Update()
    {
        float wave = Mathf.Sin(
            Time.time * frequency * Mathf.PI * 2f + phase
        );

        float t = (wave + 1f) * 0.5f;

        light2D.intensity = Mathf.Lerp(
            minIntensity,
            maxIntensity,
            t
        );
    }
}
