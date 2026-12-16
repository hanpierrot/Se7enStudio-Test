using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ResetButton : MonoBehaviour
{
    private void Awake() => GetComponent<Button>().onClick.AddListener(() => GameManager.Instance.ReloadScene());

    public void Hide() => gameObject.SetActive(false);

    public void ShowAsRestart(Transform parent, Vector2 position)
    {
        var rect = (RectTransform)transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.SetAsLastSibling();

        var label = GetComponentInChildren<Text>(true);
        if (label != null) label.text = "Restart";
        gameObject.SetActive(true);
    }
}
