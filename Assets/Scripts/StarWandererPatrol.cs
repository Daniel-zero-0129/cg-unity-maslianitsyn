using UnityEngine;

[RequireComponent(typeof(Animator))]
public class StarWandererPatrol : MonoBehaviour
{
    [Header("Orbit Around Clearing")]
    [SerializeField] private float orbitRadius = 7.0f;
    [SerializeField] private float walkSpeed = 1.6f;
    [SerializeField] private float walkDuration = 4.5f;
    [SerializeField] private float gazeDuration = 3.0f;
    [SerializeField] private float turnSpeed = 4.0f;

    private Animator _animator;
    private float _angle;
    private float _stateTimer;
    private bool _isWalking = true;
    private float _blendSpeed;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _stateTimer = walkDuration;
    }

    private void Update()
    {
        float dt = Time.deltaTime;
        _stateTimer -= dt;

        if (_stateTimer <= 0f)
        {
            _isWalking = !_isWalking;
            _stateTimer = _isWalking ? walkDuration : gazeDuration;
        }

        float targetBlend = _isWalking ? 1f : 0f;
        _blendSpeed = Mathf.MoveTowards(_blendSpeed, targetBlend, dt * 1.8f);
        _animator.SetFloat(SpeedHash, _blendSpeed);

        if (_blendSpeed > 0.05f)
        {
            float angularSpeed = (walkSpeed * _blendSpeed) / Mathf.Max(1f, orbitRadius);
            _angle += angularSpeed * dt;

            Vector3 targetPos = new Vector3(Mathf.Cos(_angle) * orbitRadius, 0f, Mathf.Sin(_angle) * orbitRadius);
            Vector3 moveDir = (targetPos - transform.position);
            moveDir.y = 0f;

            transform.position = targetPos;

            if (moveDir.sqrMagnitude > 0.0001f)
            {
                Quaternion walkRot = Quaternion.LookRotation(moveDir.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, walkRot, turnSpeed * dt);
            }
        }
        else
        {
            Vector3 toCenter = -transform.position;
            toCenter.y = 0f;
            if (toCenter.sqrMagnitude > 0.001f)
            {
                Quaternion gazeRot = Quaternion.LookRotation(toCenter.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, gazeRot, turnSpeed * 0.6f * dt);
            }
        }
    }
}