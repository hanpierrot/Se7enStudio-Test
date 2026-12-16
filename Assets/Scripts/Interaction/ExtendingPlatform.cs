using UnityEngine;

/// <summary>Đặt object ở vị trí ĐÃ MỞ trong scene; lúc chạy tự thu vào tường.</summary>
public class ExtendingPlatform : MonoBehaviour
{
    [SerializeField, Tooltip("Độ dời từ vị trí đã mở đến vị trí thu gọn (world)")]
    Vector3 retractedOffset = new Vector3(0f, 0f, -1.6f);

    Vector3 extendedPosition;
    Collider[] colliders;
    bool extended;

    void Awake()
    {
        extendedPosition = transform.position;
        colliders = GetComponentsInChildren<Collider>();
        transform.position += retractedOffset;
        SetColliders(false);
    }

    public void Extend()
    {
        if (extended) return;
        extended = true;
        SetColliders(true);
        float duration = GameManager.Instance.Config.Interaction.PlatformDuration;
        StartCoroutine(Tween.Move(transform, extendedPosition, duration));
    }

    void SetColliders(bool value)
    {
        foreach (var c in colliders) c.enabled = value;
    }
}
