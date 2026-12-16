using System.Collections;
using UnityEngine;

public class PushButton : Interactable
{
    [SerializeField, Tooltip("Theo thứ tự mở")] private ExtendingPlatform[] platforms;
    [SerializeField, Tooltip("Độ lún khi bấm (world)")] private Vector3 pressOffset = new Vector3(0f, 0f, -0.1f);

    protected override void OnInteract(Vector3 userPosition) => StartCoroutine(Press());

    private IEnumerator Press()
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
