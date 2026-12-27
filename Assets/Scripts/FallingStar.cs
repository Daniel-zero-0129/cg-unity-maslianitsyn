using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(TrailRenderer))]
public class FallingStar : MonoBehaviour
{
    [Header("Visual Feedback on Collision")]
    [SerializeField] private Color baseColor = new Color(1.0f, 0.90f, 0.55f);
    [SerializeField] private Color impactFlashColor = new Color(0.55f, 0.92f, 1.0f);
    [SerializeField] private float baseEmission = 2.0f;
    [SerializeField] private float impactEmission = 4.5f;

    [Header("Reset Rules")]
    [SerializeField] private float stayAfterImpact = 1.2f;
    [SerializeField] private float minWorldY = -4f;

    private Rigidbody _rb;
    private TrailRenderer _trail;
    private Material _matInstance;

    private float _spawnRadius;
    private float _minSpawnY;
    private float _maxSpawnY;
    private bool _hasImpacted;
    private float _impactTimer;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _trail = GetComponent<TrailRenderer>();

        Renderer rend = GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            _matInstance = rend.material;
            _trail.sharedMaterial = rend.sharedMaterial;
        }

        _trail.time = 0.8f;
        _trail.startWidth = 0.22f;
        _trail.endWidth = 0.01f;
    }

    public void InitializeBounds(float radius, float minY, float maxY, bool randomizeInitialHeight)
    {
        _spawnRadius = radius;
        _minSpawnY = minY;
        _maxSpawnY = maxY;
        RespawnInSky(randomizeInitialHeight);
    }

    private void Update()
    {
        if (transform.position.y < minWorldY)
        {
            RespawnInSky(false);
            return;
        }

        if (_hasImpacted)
        {
            _impactTimer -= Time.deltaTime;
            if (_impactTimer <= 0f)
            {
                RespawnInSky(false);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_hasImpacted) return;

        _hasImpacted = true;
        _impactTimer = stayAfterImpact;
        SetStarGlow(impactFlashColor, impactEmission);
    }

    public void RespawnInSky(bool useStaggeredHeight)
    {
        _hasImpacted = false;
        _impactTimer = 0f;

        Vector2 randomCircle = Random.insideUnitCircle * _spawnRadius;
        float height = useStaggeredHeight
            ? Random.Range(_minSpawnY * 0.5f, _maxSpawnY)
            : Random.Range(_minSpawnY, _maxSpawnY);

        transform.position = new Vector3(randomCircle.x, height, randomCircle.y);
        transform.rotation = Random.rotation;

        _rb.linearVelocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        Vector3 driftForce = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(-1.0f, 0f), Random.Range(-1.5f, 1.5f));
        _rb.AddForce(driftForce, ForceMode.Impulse);
        _rb.AddTorque(Random.insideUnitSphere * 2.5f, ForceMode.Impulse);

        SetStarGlow(baseColor, baseEmission);

        _trail.Clear();
    }

    private void SetStarGlow(Color color, float intensity)
    {
        if (_matInstance == null) return;
        _matInstance.SetColor("_BaseColor", color);
        _matInstance.EnableKeyword("_EMISSION");
        _matInstance.SetColor("_EmissionColor", color * intensity);
    }
}