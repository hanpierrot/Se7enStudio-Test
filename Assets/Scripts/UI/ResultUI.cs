using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Text message;
    [SerializeField] private string deadText = "Game Over";
    [SerializeField] private string wonText = "Victory";
    [SerializeField, Tooltip("Restart Button Position")]
    private Vector2 restartPosition = new Vector2(0f, -120f);
    [SerializeField, Min(1), Tooltip("Cỡ chữ Victory / Game Over")] private int titleFontSize = 64;
    [SerializeField] private Vector2 titlePosition = new Vector2(0f, 110f);
    [SerializeField] private Vector2 recordPosition = Vector2.zero;

    private ResetButton resetButton;
    private Text record;

    private void Start()
    {
        if (panel == null || message == null || GameManager.Instance == null)
        {
            Debug.LogError("ResultUI cần Panel, Message và GameManager.", this);
            return;
        }
        panel.SetActive(false);
        CreateTexts();
        resetButton = FindObjectOfType<ResetButton>();
        GameManager.Instance.StateChanged += OnStateChanged;
        gameObject.AddComponent<TimerHud>();
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null) GameManager.Instance.StateChanged -= OnStateChanged;
    }

    private void OnStateChanged(GameState state)
    {
        if (resetButton != null) resetButton.Hide();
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
        panel.SetActive(true);
        if (resetButton != null) resetButton.ShowAsRestart(panel.transform, restartPosition);
        yield return FadeInPanel();
    }

    private void CreateTexts()
    {
        record = Instantiate(message, message.transform.parent);
        record.name = "RecordText";
        Place(record, recordPosition, 160f);

        message.fontSize = titleFontSize;
        Place(message, titlePosition, titleFontSize * 1.5f);
    }

    private static void Place(Text text, Vector2 position, float height)
    {
        text.alignment = TextAnchor.MiddleCenter;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        var rect = text.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(600f, height);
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
        if (!panel.TryGetComponent(out CanvasGroup group)) group = panel.AddComponent<CanvasGroup>();

        float duration = GameManager.Instance.Config.Flow.FadeDuration;
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            group.alpha = t / duration;
            yield return null;
        }
        group.alpha = 1f;
    }
}
