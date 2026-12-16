using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerInteractor : MonoBehaviour
{
    private PlayerController player;
    private Collider body;
    private bool busy;

    public Interactable Current { get; private set; }

    private void Awake()
    {
        player = GetComponent<PlayerController>();
        body = GetComponent<Collider>();
    }

    private void Update() => Current = busy || !player.CanAct || !player.IsGrounded ? null : FindNearest();

    public void TryInteract()
    {
        if (Current != null && !busy) StartCoroutine(Run(Current));
    }

    private Interactable FindNearest()
    {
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

    private IEnumerator Run(Interactable target)
    {
        var settings = GameManager.Instance.Config.Interaction;
        busy = true;
        Current = null;
        player.PlayInteract(target.Center, settings.LockDuration);

        yield return new WaitForSeconds(settings.EffectDelay);
        if (player.CanAct) target.Interact(body.bounds.center);

        yield return new WaitForSeconds(Mathf.Max(0f, settings.LockDuration - settings.EffectDelay));
        busy = false;
    }
}
