using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Lớp phủ đen toàn màn hình, tự tạo lúc chạy. GameManager gắn component này.</summary>
public class ScreenFader : MonoBehaviour
{
    const float MaxStep = 0.05f; // frame đầu sau khi load thường rất dài, không để fade bị nhảy cóc

    CanvasGroup group;

    void Awake()
    {
        var overlay = new GameObject("ScreenFader",
            typeof(Canvas), typeof(GraphicRaycaster), typeof(CanvasGroup));
        overlay.transform.SetParent(transform, false);

        var canvas = overlay.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; // trên mọi UI khác

        var image = new GameObject("Black", typeof(Image)).GetComponent<Image>();
        image.color = Color.black;
        var rect = image.rectTransform;
        rect.SetParent(overlay.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        group = overlay.GetComponent<CanvasGroup>();
        SetAlpha(1f);
    }

    public void FadeIn(float duration) => Run(0f, duration, null);

    public void FadeOut(float duration, Action done) => Run(1f, duration, done);

    void Run(float target, float duration, Action done)
    {
        StopAllCoroutines();
        StartCoroutine(Fade(target, duration, done));
    }

    IEnumerator Fade(float target, float duration, Action done)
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

    // Chỉ chặn chuột khi lớp phủ còn nhìn thấy
    void SetAlpha(float alpha)
    {
        group.alpha = alpha;
        group.blocksRaycasts = alpha > 0.01f;
    }
}
