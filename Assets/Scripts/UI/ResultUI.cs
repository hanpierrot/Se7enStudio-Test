using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Hiện thông báo thắng/thua. Gắn trên Canvas.</summary>
public class ResultUI : MonoBehaviour
{
    [SerializeField, Tooltip("Panel con của Canvas, tự ẩn khi bắt đầu")] GameObject panel;
    [SerializeField] Text message;
    [SerializeField] string deadText = "Bạn đã chết";
    [SerializeField] string wonText = "Hoàn thành";

    void Start()
    {
        if (panel == null || message == null || GameManager.Instance == null)
        {
            Debug.LogError("ResultUI cần Panel, Message và GameManager.", this);
            return;
        }
        panel.SetActive(false);
        GameManager.Instance.StateChanged += OnStateChanged;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.StateChanged -= OnStateChanged;
    }

    void OnStateChanged(GameState state) => StartCoroutine(Show(state));

    IEnumerator Show(GameState state)
    {
        // Khi chết, chờ animation ngã xong
        if (state == GameState.Dead)
            yield return new WaitForSeconds(GameManager.Instance.Config.Flow.DeathPanelDelay);

        message.text = state == GameState.Dead ? deadText : wonText;
        panel.SetActive(true);
    }
}
