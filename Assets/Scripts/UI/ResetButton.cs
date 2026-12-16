using UnityEngine;
using UnityEngine.UI;

/// <summary>Nút Reset ở góc; khi kết thúc ván thì chuyển vào bảng kết quả thành Restart.</summary>
[RequireComponent(typeof(Button))]
public class ResetButton : MonoBehaviour
{
    void Awake() => GetComponent<Button>().onClick.AddListener(() => GameManager.Instance.ReloadScene());

    public void Hide() => gameObject.SetActive(false);

    /// <param name="position">Vị trí so với tâm của parent</param>
    public void ShowAsRestart(Transform parent, Vector2 position)
    {
        var rect = (RectTransform)transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.SetAsLastSibling(); // không bị chữ che mất cú bấm

        var label = GetComponentInChildren<Text>(true);
        if (label != null) label.text = "Restart";
        gameObject.SetActive(true);
    }
}
