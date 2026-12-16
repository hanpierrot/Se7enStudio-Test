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
}
