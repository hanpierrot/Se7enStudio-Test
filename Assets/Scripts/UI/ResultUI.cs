using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private Text message;
    [SerializeField] private Text record;
    [SerializeField] private GameObject resetButton;
    [SerializeField] private string deadText = "Game Over";
    [SerializeField] private string wonText = "Victory";

    private void Start()
    {
        if (panel == null || panelGroup == null || message == null || record == null
            || resetButton == null || GameManager.Instance == null)
        {
            Debug.LogError("ResultUI chưa được gán đủ tham chiếu.", this);
            return;
        }
        panel.SetActive(false);
        GameManager.Instance.StateChanged += OnStateChanged;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState state)
    {
        resetButton.SetActive(false);
        StartCoroutine(Show(state));
    }

    private IEnumerator Show(GameState state)
    {
        if (state == GameState.Dead)
            yield return new WaitForSeconds(GameManager.Instance.Config.Flow.DeathPanelDelay);

        bool won = state == GameState.Won;
        message.text = won ? wonText : deadText;
        record.gameObject.SetActive(won);
        if (won) record.text = RecordMessage();
        panelGroup.alpha = 0f;
        panel.SetActive(true);
        yield return FadeInPanel();
    }

    private static string RecordMessage()
    {
        var timer = GameManager.Instance.Timer;
        string text = $"Time: {RunTimer.Format(timer.Elapsed)}" +
                      $"\nBest Time: {RunTimer.Format(timer.BestTime)}";
        return timer.IsNewRecord ? text + "\nNew Record!" : text;
    }

    private IEnumerator FadeInPanel()
    {
        float duration = GameManager.Instance.Config.Flow.FadeDuration;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            panelGroup.alpha = t / duration;
            yield return null;
        }
        panelGroup.alpha = 1f;
    }
}
