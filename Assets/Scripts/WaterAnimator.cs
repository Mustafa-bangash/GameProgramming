using UnityEngine;
using UnityEngine.Tilemaps;

public class WaterAnimator : MonoBehaviour
{
    private Tilemap tilemap;
    public float waveSpeed = 1.5f;

    void Start()
    {
        tilemap = GetComponent<Tilemap>();
    }

    void Update()
    {
        float wave = (Mathf.Sin(Time.time * waveSpeed) + 1f) / 2f;

        Color waterColor = new Color(
            0f,
            Mathf.Lerp(0.5f, 0.8f, wave),
            Mathf.Lerp(0.8f, 1f, wave),
            Mathf.Lerp(0.7f, 1f, wave)
        );

        tilemap.color = waterColor;
    }
}