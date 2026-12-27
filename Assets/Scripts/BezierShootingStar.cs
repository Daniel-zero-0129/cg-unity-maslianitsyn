using UnityEngine;

[RequireComponent(typeof(TrailRenderer))]
public class BezierShootingStar : MonoBehaviour
{
    [Header("Cubic Bezier Control Points (World Space)")]
    [SerializeField] private Vector3 p0 = new Vector3(-12f, 6f, 4f);
    [SerializeField] private Vector3 p1 = new Vector3(-4f, 12f, -6f);
    [SerializeField] private Vector3 p2 = new Vector3(5f, 11f, 8f);
    [SerializeField] private Vector3 p3 = new Vector3(12f, 5f, -3f);

    [Header("Motion Settings")]
    [SerializeField] private float duration = 6f;
    [SerializeField] private bool pingPong = true;

    private float _timer;

    private void Start()
    {
        TrailRenderer trail = GetComponent<TrailRenderer>();
        trail.time = 1.4f;
        trail.startWidth = 0.28f;
        trail.endWidth = 0.02f;

        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null && mr.sharedMaterial != null)
        {
            trail.sharedMaterial = mr.sharedMaterial;
        }
    }

    private void Update()
    {
        _timer += Time.deltaTime / Mathf.Max(0.1f, duration);
        float t = pingPong ? Mathf.PingPong(_timer, 1f) : Mathf.Repeat(_timer, 1f);

        Vector3 currentPos = EvaluateDeCasteljau(p0, p1, p2, p3, t);
        Vector3 nextPos = EvaluateDeCasteljau(p0, p1, p2, p3, Mathf.Clamp01(t + 0.01f));

        transform.position = currentPos;

        Vector3 tangent = nextPos - currentPos;
        if (tangent.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(tangent.normalized, Vector3.up);
        }
    }

    public static Vector3 EvaluateDeCasteljau(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        Vector3 ab = Vector3.Lerp(a, b, t);
        Vector3 bc = Vector3.Lerp(b, c, t);
        Vector3 cd = Vector3.Lerp(c, d, t);

        Vector3 abc = Vector3.Lerp(ab, bc, t);
        Vector3 bcd = Vector3.Lerp(bc, cd, t);

        return Vector3.Lerp(abc, bcd, t);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Vector3 prev = p0;
        const int steps = 32;
        for (int i = 1; i <= steps; i++)
        {
            float t = (float)i / steps;
            Vector3 next = EvaluateDeCasteljau(p0, p1, p2, p3, t);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(p0, 0.2f);
        Gizmos.DrawSphere(p1, 0.2f);
        Gizmos.DrawSphere(p2, 0.2f);
        Gizmos.DrawSphere(p3, 0.2f);
    }
}