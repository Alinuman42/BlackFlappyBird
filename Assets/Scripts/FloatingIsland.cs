
using UnityEngine;

public class FloatingIsland : MonoBehaviour
{
    [Header("Floating Settings")]
    public float amplitude = 0.15f; // hareket mesafesi     
    public float frequency = 0.10f; // Hareket frekansi

    [Header("Rotation Settings")]
    public float rotationAmount = 0.3f;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private float offset;

    void Start()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
        offset = Random.Range(0f, Mathf.PI * 2f);
    }                               // PI Numarasi

    void Update()
    {
        float wave = Mathf.Sin(
            Time.time * frequency * Mathf.PI * 2f + offset
        );              

        transform.localPosition =
            startPosition + Vector3.up * wave * amplitude;

        transform.localRotation =
            startRotation *
            Quaternion.Euler(0, 0, wave * rotationAmount);
    }
}
