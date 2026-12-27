using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ProceduralPerlinTexture : MonoBehaviour
{
    [SerializeField] private int resolution = 256;
    [SerializeField] private float noiseScale = 10f;
    [SerializeField] private Color deepColor = new Color(0.07f, 0.10f, 0.22f);
    [SerializeField] private Color glowColor = new Color(0.45f, 0.78f, 1.0f);

    private void Start()
    {
        Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, true);
        tex.filterMode = FilterMode.Trilinear;
        tex.wrapMode = TextureWrapMode.Repeat;

        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float u = (float)x / resolution;
                float v = (float)y / resolution;

                float n = Mathf.PerlinNoise(u * noiseScale, v * noiseScale);
                float dist = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
                float ring = Mathf.Sin(dist * 38f) * 0.5f + 0.5f;

                float t = Mathf.Clamp01(n * 0.65f + ring * 0.35f);
                tex.SetPixel(x, y, Color.Lerp(deepColor, glowColor, t));
            }
        }

        tex.Apply(true);

        Material mat = GetComponent<Renderer>().material;
        mat.SetTexture("_BaseMap", tex);
    }
}