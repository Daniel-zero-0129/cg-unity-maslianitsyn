using UnityEngine;

public class SuspendedStarSystem : MonoBehaviour
{
    [Header("Hierarchy References (Parent -> Child -> Grandchild)")]
    [SerializeField] private Transform centralStar;  // Child
    [SerializeField] private Transform orbitStar;    // Grandchild

    [Header("Transform & Quaternion Settings")]
    [SerializeField] private float floatAmplitude = 0.45f;
    [SerializeField] private float floatSpeed = 1.2f;
    [SerializeField] private float parentRotationSpeed = 18f;
    [SerializeField] private float slerpSpeed = 2.5f;
    [SerializeField] private float pulseSpeed = 2.0f;
    [SerializeField] private float pulseAmount = 0.12f;

    private Vector3 _initialPosition;
    private Vector3 _initialChildScale;
    private float _elapsedTime;

    private void Start()
    {
        _initialPosition = transform.position;
        if (centralStar != null)
        {
            _initialChildScale = centralStar.localScale;
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        _elapsedTime += dt;

        float newY = _initialPosition.y + Mathf.Sin(_elapsedTime * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(_initialPosition.x, newY, _initialPosition.z);
        transform.Rotate(Vector3.up, parentRotationSpeed * dt, Space.World);

        if (centralStar != null)
        {
            Vector3 lookDirection = new Vector3(
                Mathf.Cos(_elapsedTime * 0.7f),
                Mathf.Sin(_elapsedTime * 0.5f) * 0.4f,
                Mathf.Sin(_elapsedTime * 0.7f)
            ).normalized;

            Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            centralStar.localRotation = Quaternion.Slerp(centralStar.localRotation, targetRotation, slerpSpeed * dt);

            float scaleFactor = 1f + Mathf.Sin(_elapsedTime * pulseSpeed) * pulseAmount;
            centralStar.localScale = _initialChildScale * scaleFactor;
        }

        if (orbitStar != null)
        {
            orbitStar.Rotate(new Vector3(45f, 90f, 30f) * dt, Space.Self);
        }
    }
}