using UnityEngine;
using UnityEngine.UI;

public class TimerHud : MonoBehaviour
{
    private Text label;

    private void Awake()
    {
        var go = new GameObject("TimerText", typeof(Text), typeof(Outline));
        go.layer = gameObject.layer;

        label = go.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 32;
        label.color = Color.white;
        label.raycastTarget = false;

        var rect = label.rectTransform;
        rect.SetParent(transform, false);
        rect.SetAsFirstSibling();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(30f, -30f);
        rect.sizeDelta = new Vector2(260f, 50f);
    }

    private void Update() => label.text = RunTimer.Format(GameManager.Instance.Timer.Elapsed);
}
