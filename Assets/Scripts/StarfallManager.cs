using UnityEngine;

public class StarfallManager : MonoBehaviour
{
    [Header("Starfall Pool Settings")]
    [SerializeField] private FallingStar starPrefab;
    [SerializeField] private int starCount = 14;
    [SerializeField] private float spawnRadius = 15f;
    [SerializeField] private float minSpawnHeight = 14f;
    [SerializeField] private float maxSpawnHeight = 26f;

    private void Start()
    {
        if (starPrefab == null) return;

        for (int i = 0; i < starCount; i++)
        {
            FallingStar star = Instantiate(starPrefab, transform);
            star.name = $"FallingStar_{i + 1:00}";
            star.InitializeBounds(spawnRadius, minSpawnHeight, maxSpawnHeight, randomizeInitialHeight: true);
        }
    }
}