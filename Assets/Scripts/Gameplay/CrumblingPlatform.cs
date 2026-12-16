using System.Collections;
using UnityEngine;

public class CrumblingPlatform : MonoBehaviour
{
    private const float FallLifetime = 1.5f;

    private bool triggered;

    public void Step()
    {
        if (triggered) return;
        triggered = true;
        StartCoroutine(Crumble());
    }

    private IEnumerator Crumble()
    {
        var config = GameManager.Instance.Config;
        yield return Tween.Shake(transform, Vector3.up, config.Traps.ShakeAmplitude, config.Traps.CrumbleDelay);

        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
        ThirdPersonCamera.ShakeCurrent();

        float velocity = 0f;
        for (float t = 0f; t < FallLifetime; t += Time.deltaTime)
        {
            velocity += config.Jump.Gravity * Time.deltaTime;
            transform.position += Vector3.up * (velocity * Time.deltaTime);
            yield return null;
        }
        gameObject.SetActive(false);
    }
}
