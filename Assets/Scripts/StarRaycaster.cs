using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class StarRaycaster : MonoBehaviour
{
    [SerializeField] private float maxRayDistance = 100f;
    private Camera _cam;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
    }

    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

        Vector2 screenPos = mouse.position.ReadValue();
        Ray ray = _cam.ScreenPointToRay(screenPos);

        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance))
        {
            ClickableStar star = hit.collider.GetComponent<ClickableStar>();
            if (star != null)
            {
                star.OnStarClicked();
            }
        }
    }
}