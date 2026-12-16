using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField, Tooltip("Nút icon, là con của Canvas")] private Button button;
    [SerializeField, Tooltip("Khoảng cách tối thiểu tới mép màn hình (pixel)")] private float screenMargin = 60f;

    private void Awake()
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

    private void LateUpdate()
    {
        var target = interactor.Current;
        var view = Camera.main;
        Vector3 point = target != null && view != null
            ? view.WorldToScreenPoint(target.PromptPosition)
            : Vector3.zero;

        bool visible = point.z > 0f;
        button.gameObject.SetActive(visible);
        if (!visible) return;

        point.x = Mathf.Clamp(point.x, screenMargin, Screen.width - screenMargin);
        point.y = Mathf.Clamp(point.y, screenMargin, Screen.height - screenMargin);
        point.z = 0f;
        button.transform.position = point;
    }

    private void OnClick()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        interactor.TryInteract();
    }
}
