using UnityEngine;
using UnityEngine.EventSystems;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField, Tooltip("Object Player")] private Transform target;
    [SerializeField, Tooltip("Các layer có thể che camera")] private LayerMask obstacleLayers = ~0;

    private readonly RaycastHit[] hits = new RaycastHit[16];
    private GameConfig config;
    private float yaw;
    private float pitch = 20f;
    private float currentDistance;
    private bool dragging;
    private float shakeTimer;

    private static ThirdPersonCamera current;

    private void OnEnable() => current = this;

    public static void ShakeCurrent()
    {
        if (current != null && current.config != null) current.shakeTimer = current.config.Camera.ShakeDuration;
    }

    private void Start()
    {
        config = GameManager.Instance != null ? GameManager.Instance.Config : null;
        if (config == null || target == null)
        {
            Debug.LogError("ThirdPersonCamera cần Target và GameManager có GameConfig.", this);
            enabled = false;
            return;
        }

        yaw = target.eulerAngles.y;
        currentDistance = config.Camera.Distance;
    }

    private void Update()
    {
        var settings = config.Camera;

        if (Input.GetMouseButtonDown(0)) dragging = !IsPointerOverUI();
        if (!Input.GetMouseButton(0)) dragging = false;
        if (!dragging) return;

        yaw += Input.GetAxis("Mouse X") * settings.MouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * settings.MouseSensitivity;
        pitch = Mathf.Clamp(pitch, settings.MinPitch, settings.MaxPitch);
    }

    private void LateUpdate()
    {
        var settings = config.Camera;
        Vector3 pivot = target.position + Vector3.up * settings.PivotHeight;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 back = rotation * Vector3.back;

        float free = FreeDistance(pivot, back, settings);
        currentDistance = free < currentDistance
            ? free
            : Mathf.MoveTowards(currentDistance, free, settings.ZoomOutSpeed * Time.deltaTime);

        transform.SetPositionAndRotation(pivot + back * currentDistance + ShakeOffset(settings), rotation);
    }

    private Vector3 ShakeOffset(GameConfig.CameraSettings settings)
    {
        if (shakeTimer <= 0f) return Vector3.zero;
        float fade = shakeTimer / settings.ShakeDuration;
        shakeTimer -= Time.deltaTime;
        return Random.insideUnitSphere * (settings.ShakeStrength * fade);
    }

    private float FreeDistance(Vector3 pivot, Vector3 direction, GameConfig.CameraSettings settings)
    {
        int count = Physics.SphereCastNonAlloc(pivot, settings.CollisionRadius, direction, hits,
            settings.Distance, obstacleLayers, QueryTriggerInteraction.Ignore);

        float nearest = settings.Distance;
        for (int i = 0; i < count; i++)
        {
            if (hits[i].distance <= 0f || hits[i].transform.IsChildOf(target)) continue;
            nearest = Mathf.Min(nearest, hits[i].distance);
        }
        return nearest;
    }

    private static bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
