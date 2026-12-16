using System.Collections;
using UnityEngine;

public static class Tween
{
    public static IEnumerator Move(Transform target, Vector3 destination, float duration)
    {
        Vector3 start = target.position;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            target.position = Vector3.Lerp(start, destination, Mathf.SmoothStep(0f, 1f, t / duration));
            yield return null;
        }
        target.position = destination;
    }

    /// <summary>Rung qua lại theo một trục rồi trả về chỗ cũ.</summary>
    public static IEnumerator Shake(Transform target, Vector3 axis, float amplitude, float duration)
    {
        const float Frequency = 25f;
        Vector3 origin = target.position;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            target.position = origin + axis * (Mathf.Sin(t * Frequency * Mathf.PI * 2f) * amplitude);
            yield return null;
        }
        target.position = origin;
    }
}
