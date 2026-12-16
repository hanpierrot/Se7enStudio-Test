using UnityEngine;

/// <summary>Vùng gây chết (bẫy, vực). Gắn lên object có Collider bật Is Trigger.</summary>
[RequireComponent(typeof(Collider))]
public class Hazard : MonoBehaviour
{
    // Chạy khi vừa thêm component trong Editor
    void Reset() => GetComponent<Collider>().isTrigger = true;

    void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<PlayerController>();
        if (player != null) player.Die();
    }
}
