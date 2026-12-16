using System;
using System.Collections;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    private const float MaxStep = 0.05f;

    [SerializeField] private CanvasGroup group;

    private void Awake() => SetAlpha(1f);

    public void FadeIn(float duration) => Run(0f, duration, null);

    public void FadeOut(float duration, Action done) => Run(1f, duration, done);

    private void Run(float target, float duration, Action done)
    {
        StopAllCoroutines();
        StartCoroutine(Fade(target, duration, done));
    }

    private IEnumerator Fade(float target, float duration, Action done)
    {
        float start = group.alpha;
        for (float t = 0f; t < duration; t += Mathf.Min(Time.unscaledDeltaTime, MaxStep))
        {
            SetAlpha(Mathf.Lerp(start, target, t / duration));
            yield return null;
        }
        SetAlpha(target);
        done?.Invoke();
    }

    private void SetAlpha(float alpha)
    {
        group.alpha = alpha;
        group.blocksRaycasts = alpha > 0.01f;
    }
}
