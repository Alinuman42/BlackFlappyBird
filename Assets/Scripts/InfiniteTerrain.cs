
using UnityEngine;

public class InfiniteTerrain : MonoBehaviour
{
    [Header("References")]
    public Camera targetCamera;
    public SpriteRenderer terrainA;
    public SpriteRenderer terrainB;

    [Header("Movement")]
    public float speed = 3f;

    private float width;

    void Start()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null ||
            terrainA == null || terrainB == null)
        {
            enabled = false;
            return;
        }

        width = terrainA.bounds.size.x;

        terrainA.flipX = false;
        terrainB.flipX = true;

        terrainB.transform.position =
            terrainA.transform.position
            + Vector3.right * width;
    }

    void Update()
    {
        float cameraLeft =
            targetCamera.transform.position.x
            - targetCamera.orthographicSize
            * targetCamera.aspect;

        float movement = speed * Time.deltaTime;

        MoveTile(terrainA.transform, movement, cameraLeft);
        MoveTile(terrainB.transform, movement, cameraLeft);
    }

    void MoveTile(Transform tile, float movement,
                  float cameraLeft)
    {
        Vector3 position = tile.position;
        position.x -= movement;

        float start = cameraLeft - width / 2f;

        position.x = start + Mathf.Repeat(
            position.x - start, width * 2f
        );

        tile.position = position;
    }
}
