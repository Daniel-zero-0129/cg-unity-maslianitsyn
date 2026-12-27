using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class ProceduralClearing : MonoBehaviour
{
    [Header("Clearing Dimensions")]
    [SerializeField] private int gridSize = 50;
    [SerializeField] private float worldSize = 40f;

    [Header("Terrain Shape")]
    [SerializeField] private float clearingRadius = 8f;
    [SerializeField] private float hillHeight = 3.5f;
    [SerializeField] private float noiseScale = 0.12f;
    [SerializeField] private float uvTiling = 8f;

    private void Awake()
    {
        GenerateClearing();
    }

    [ContextMenu("Generate Clearing")]
    public void GenerateClearing()
    {
        Mesh mesh = new Mesh { name = "ProceduralNightClearing" };

        int vertsPerLine = gridSize + 1;
        Vector3[] vertices = new Vector3[vertsPerLine * vertsPerLine];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[gridSize * gridSize * 6];

        float halfSize = worldSize * 0.5f;
        float step = worldSize / gridSize;

        for (int z = 0, i = 0; z <= gridSize; z++)
        {
            for (int x = 0; x <= gridSize; x++, i++)
            {
                float posX = x * step - halfSize;
                float posZ = z * step - halfSize;

                float distFromCenter = Mathf.Sqrt(posX * posX + posZ * posZ);
                float edgeFactor = Mathf.Clamp01((distFromCenter - clearingRadius) / (halfSize - clearingRadius));
                edgeFactor = edgeFactor * edgeFactor;
                float noise = Mathf.PerlinNoise(posX * noiseScale + 100f, posZ * noiseScale + 100f);
                float posY = noise * hillHeight * edgeFactor;

                vertices[i] = new Vector3(posX, posY, posZ);
                uvs[i] = new Vector2((float)x / gridSize * uvTiling, (float)z / gridSize * uvTiling);
            }
        }
        for (int z = 0, ti = 0, vi = 0; z < gridSize; z++, vi++)
        {
            for (int x = 0; x < gridSize; x++, ti += 6, vi++)
            {
                triangles[ti] = vi;
                triangles[ti + 1] = vi + vertsPerLine;
                triangles[ti + 2] = vi + 1;

                triangles[ti + 3] = vi + 1;
                triangles[ti + 4] = vi + vertsPerLine;
                triangles[ti + 5] = vi + vertsPerLine + 1;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
        GetComponent<MeshCollider>().sharedMesh = mesh;
    }
}