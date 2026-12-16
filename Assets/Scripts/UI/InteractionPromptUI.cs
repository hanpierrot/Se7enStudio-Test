using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Icon tương tác bám theo vật trên màn hình. Gắn trên Canvas (Screen Space - Overlay).</summary>
public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] PlayerInteractor interactor;
    [SerializeField, Tooltip("Nút icon, là con của Canvas")] Button button;
    [SerializeField, Tooltip("Khoảng cách tối thiểu tới mép màn hình (pixel)")] float screenMargin = 60f;

    void Awake()
    {
        if (interactor == null || button == null)
        {
            Debug.LogError("InteractionPromptUI cần gán Interactor và Button.", this);
            enabled = false;
            return;
        }
        button.onClick.AddListener(OnClick);
        button.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        var target = interactor.Current;
        var view = Camera.main;
        Vector3 point = target != null && view != null
            ? view.WorldToScreenPoint(target.PromptPosition)
            : Vector3.zero;

        bool visible = point.z > 0f; // z <= 0: không có vật hoặc vật ở sau camera
        button.gameObject.SetActive(visible);
        if (!visible) return;

        point.x = Mathf.Clamp(point.x, screenMargin, Screen.width - screenMargin);
        point.y = Mathf.Clamp(point.y, screenMargin, Screen.height - screenMargin);
        point.z = 0f;
        button.transform.position = point;
    }

    void OnClick()
    {
        // Bỏ chọn, nếu không phím Space sẽ "bấm" lại nút này
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        interactor.TryInteract();
    }
}
