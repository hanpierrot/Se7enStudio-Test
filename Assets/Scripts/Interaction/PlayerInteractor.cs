using System.Collections;
using UnityEngine;

/// <summary>Chọn vật tương tác gần nhất trong tầm và thực hiện tương tác.</summary>
[RequireComponent(typeof(PlayerController))]
public class PlayerInteractor : MonoBehaviour
{
    PlayerController player;
    Collider body;
    bool busy;

    /// <summary>Vật đang tương tác được, null nếu không có.</summary>
    public Interactable Current { get; private set; }

    void Awake()
    {
        player = GetComponent<PlayerController>();
        body = GetComponent<Collider>();
    }

    void Update() => Current = busy || !player.CanAct || !player.IsGrounded ? null : FindNearest();

    public void TryInteract()
    {
        if (Current != null && !busy) StartCoroutine(Run(Current));
    }

    Interactable FindNearest()
    {
        // Đo từ tâm thân người, không phải từ chân
        Vector3 origin = body.bounds.center;
        float best = GameManager.Instance.Config.Interaction.Range;
        Interactable nearest = null;

        foreach (var item in Interactable.Active)
        {
            if (item.IsUsed) continue;
            float distance = item.DistanceFrom(origin);
            if (distance > best) continue;
            best = distance;
            nearest = item;
        }
        return nearest;
    }

    IEnumerator Run(Interactable target)
    {
        var settings = GameManager.Instance.Config.Interaction;
        busy = true;
        Current = null;
        player.PlayInteract(target.Center, settings.LockDuration);

        // Chờ tay vươn tới rồi vật mới phản ứng
        yield return new WaitForSeconds(settings.EffectDelay);
        if (player.CanAct) target.Interact(body.bounds.center);

        yield return new WaitForSeconds(Mathf.Max(0f, settings.LockDuration - settings.EffectDelay));
        busy = false;
    }
}
