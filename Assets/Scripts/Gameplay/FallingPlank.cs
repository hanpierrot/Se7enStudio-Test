using System.Collections;
using UnityEngine;

/// <summary>Thanh gỗ rung rồi đổ khi Player đến gần; chỉ gây chết khi đang đổ.</summary>
[RequireComponent(typeof(Collider))]
public class FallingPlank : MonoBehaviour
{
    [SerializeField, Tooltip("Hướng đổ (world, nằm ngang)")] Vector3 fallDirection = Vector3.right;
    [SerializeField, Range(0f, 120f), Tooltip("Góc đổ tính từ tư thế ban đầu")] float fallAngle = 100f;

    PlayerController player;
    Collider playerBody;
    Collider plank;
    Bounds bounds;
    bool triggered;

    Vector3 Direction => Vector3.ProjectOnPlane(fallDirection, Vector3.up).normalized;

    void Start()
    {
        plank = GetComponent<Collider>();
        bounds = plank.bounds;
        player = FindObjectOfType<PlayerController>();
        if (player != null) playerBody = player.GetComponent<Collider>();
    }

    void Update()
    {
        if (triggered || playerBody == null || !player.IsAlive) return;

        // Vùng phát hiện = phần thanh gỗ sẽ quét qua, nới thêm một khoảng
        Bounds zone = bounds;
        zone.Encapsulate(bounds.center + Direction * bounds.size.y);
        zone.Expand(GameManager.Instance.Config.Traps.PlankTriggerMargin * 2f);

        if (zone.Contains(playerBody.bounds.center)) StartCoroutine(Fall());
    }

    IEnumerator Fall()
    {
        triggered = true;
        var settings = GameManager.Instance.Config.Traps;
        Vector3 direction = Direction;

        yield return Tween.Shake(transform, direction, settings.ShakeAmplitude, settings.PlankDelay);

        // Bản lề ở mép dưới, phía đổ xuống
        float reach = Mathf.Abs(Vector3.Dot(bounds.extents, direction));
        Vector3 hinge = bounds.center + direction * reach - Vector3.up * bounds.extents.y;
        Vector3 axis = Vector3.Cross(Vector3.up, direction);

        float angle = 0f;
        for (float t = 0f; angle < fallAngle; t += Time.deltaTime)
        {
            float progress = Mathf.Clamp01(t / Mathf.Max(0.01f, settings.PlankFallDuration));
            float next = fallAngle * progress * progress; // đổ nhanh dần
            transform.RotateAround(hinge, axis, next - angle);
            angle = next;
            if (HitsPlayer()) player.Die();
            yield return null;
        }
        ThirdPersonCamera.ShakeCurrent(); // gỗ đập xuống
    }

    bool HitsPlayer()
    {
        return Physics.ComputePenetration(
            playerBody, playerBody.transform.position, playerBody.transform.rotation,
            plank, transform.position, transform.rotation,
            out _, out _);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.TryGetComponent(out Renderer r) ? r.bounds.center : transform.position,
            Direction * 3f);
    }
}
