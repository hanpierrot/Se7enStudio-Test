using UnityEngine;

/// <summary>Vùng về đích. Gắn lên object có Collider bật Is Trigger.</summary>
[RequireComponent(typeof(Collider))]
public class GoalZone : MonoBehaviour
{
    void Reset() => GetComponent<Collider>().isTrigger = true;

    void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<PlayerController>();
        if (player != null) player.Finish();
    }
}
