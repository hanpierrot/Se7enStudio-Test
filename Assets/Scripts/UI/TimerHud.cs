using UnityEngine;
using UnityEngine.UI;

/// <summary>Đồng hồ góc trên trái, tự tạo Text lúc chạy. Được gắn lên Canvas.</summary>
public class TimerHud : MonoBehaviour
{
    Text label;

    void Awake()
    {
        var go = new GameObject("TimerText", typeof(Text), typeof(Outline));
        go.layer = gameObject.layer;

        label = go.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 32;
        label.color = Color.white;
        label.raycastTarget = false; // không chặn kéo chuột xoay camera

        var rect = label.rectTransform;
        rect.SetParent(transform, false);
        rect.SetAsFirstSibling(); // nằm dưới bảng kết quả
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(30f, -30f);
        rect.sizeDelta = new Vector2(260f, 50f);
    }

    void Update() => label.text = RunTimer.Format(GameManager.Instance.Timer.Elapsed);
}
