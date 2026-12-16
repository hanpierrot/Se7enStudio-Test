using System.Collections;
using UnityEngine;

/// <summary>Nút bấm: lún vào rồi mở lần lượt các platform.</summary>
public class PushButton : Interactable
{
    [SerializeField, Tooltip("Theo thứ tự mở")] ExtendingPlatform[] platforms;
    [SerializeField, Tooltip("Độ lún khi bấm (world)")] Vector3 pressOffset = new Vector3(0f, 0f, -0.1f);

    protected override void OnInteract(Vector3 userPosition) => StartCoroutine(Press());

    IEnumerator Press()
    {
        var settings = GameManager.Instance.Config.Interaction;
        yield return Tween.Move(transform, transform.position + pressOffset, settings.ButtonPressDuration);

        foreach (var platform in platforms)
        {
            if (platform == null) continue;
            platform.Extend();
            yield return new WaitForSeconds(settings.PlatformStagger);
        }
    }
}
