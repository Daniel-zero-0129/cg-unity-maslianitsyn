using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class NightCameraController : MonoBehaviour
{
    [Header("Movement (Perspective Mode)")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float lookSensitivity = 0.2f;
    [SerializeField] private float minHeight = 1.2f;

    [Header("Projection Switch (Press P)")]
    [SerializeField] private Vector3 orthoPosition = new Vector3(0f, 20f, 0f);
    [SerializeField] private float orthoSize = 12f;
    [SerializeField] private float minFov = 35f;
    [SerializeField] private float maxFov = 85f;

    private Camera _cam;
    private float _yaw;
    private float _pitch;

    private Vector3 _savedPerspPos;
    private Quaternion _savedPerspRot;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
        Vector3 angles = transform.eulerAngles;
        _yaw = angles.y;
        _pitch = angles.x;
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        if (keyboard.pKey.wasPressedThisFrame)
        {
            ToggleProjection();
        }

        float scroll = mouse.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.01f)
        {
            if (_cam.orthographic)
                _cam.orthographicSize = Mathf.Clamp(_cam.orthographicSize - scroll * 0.01f, 5f, 25f);
            else
                _cam.fieldOfView = Mathf.Clamp(_cam.fieldOfView - scroll * 0.02f, minFov, maxFov);
        }

        if (_cam.orthographic) return;

        if (mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            _yaw += delta.x * lookSensitivity;
            _pitch = Mathf.Clamp(_pitch - delta.y * lookSensitivity, -80f, 80f);
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        Vector3 move = Vector3.zero;
        if (keyboard.wKey.isPressed) move += transform.forward;
        if (keyboard.sKey.isPressed) move -= transform.forward;
        if (keyboard.dKey.isPressed) move += transform.right;
        if (keyboard.aKey.isPressed) move -= transform.right;
        if (keyboard.eKey.isPressed) move += Vector3.up;
        if (keyboard.qKey.isPressed) move -= Vector3.up;

        if (move.sqrMagnitude > 0.001f)
        {
            Vector3 nextPos = transform.position + move.normalized * (moveSpeed * Time.deltaTime);
            nextPos.y = Mathf.Max(nextPos.y, minHeight);
            transform.position = nextPos;
        }
    }

    public void ToggleProjection()
    {
        if (!_cam.orthographic)
        {
            _savedPerspPos = transform.position;
            _savedPerspRot = transform.rotation;

            _cam.orthographic = true;
            _cam.orthographicSize = orthoSize;
            transform.position = orthoPosition;
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
        else
        {
            _cam.orthographic = false;
            transform.position = _savedPerspPos;
            transform.rotation = _savedPerspRot;

            Vector3 angles = transform.eulerAngles;
            _yaw = angles.y;
            _pitch = angles.x > 180f ? angles.x - 360f : angles.x;
        }
    }
}