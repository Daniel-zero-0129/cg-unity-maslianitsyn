using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ClickableStar : MonoBehaviour
{
    [SerializeField] private Color[] palette =
    {
        new Color(1.0f, 0.85f, 0.45f),
        new Color(0.45f, 0.85f, 1.0f), 
        new Color(0.85f, 0.55f, 1.0f), 
        new Color(0.55f, 1.0f, 0.75f) 
    };

    [SerializeField] private float emissionIntensity = 2.5f;
    [SerializeField] private float pulseMultiplier = 1.35f;

    private Material _materialInstance;
    private int _colorIndex;
    private Vector3 _baseScale;
    private float _pulseTimer;

    private void Awake()
    {
        _materialInstance = GetComponent<Renderer>().material;
        _baseScale = transform.localScale;
    }

    private void Update()
    {
        if (_pulseTimer > 0f)
        {
            _pulseTimer -= Time.deltaTime * 3f;
            float factor = 1f + Mathf.Sin(Mathf.Clamp01(_pulseTimer) * Mathf.PI) * (pulseMultiplier - 1f);
            transform.localScale = _baseScale * factor;
        }
    }

    public void OnStarClicked()
    {
        _colorIndex = (_colorIndex + 1) % palette.Length;
        Color nextColor = palette[_colorIndex];

        if (_materialInstance != null)
        {
            _materialInstance.SetColor("_BaseColor", nextColor);
            _materialInstance.EnableKeyword("_EMISSION");
            _materialInstance.SetColor("_EmissionColor", nextColor * emissionIntensity);
        }

        _pulseTimer = 1f;
        Debug.Log($"[Raycast] Star activated: {gameObject.name}");
    }
}