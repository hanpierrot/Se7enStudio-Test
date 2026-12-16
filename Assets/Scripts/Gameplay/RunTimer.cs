using UnityEngine;

public class RunTimer : MonoBehaviour
{
    private const string BestTimeKey = "BestTime";

    private bool started;

    public float Elapsed { get; private set; }
    public bool IsNewRecord { get; private set; }
    public float BestTime => PlayerPrefs.GetFloat(BestTimeKey, 0f);

    private void Awake() => GameManager.Instance.StateChanged += OnStateChanged;

    private void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;

        if (!started)
            started = Input.GetAxisRaw("Horizontal") != 0f || Input.GetAxisRaw("Vertical") != 0f
                      || Input.GetButtonDown("Jump");

        if (started) Elapsed += Time.deltaTime;
    }

    private void OnStateChanged(GameState state)
    {
        if (state != GameState.Won) return;
        float best = BestTime;
        IsNewRecord = best <= 0f || Elapsed < best;
        if (!IsNewRecord) return;
        PlayerPrefs.SetFloat(BestTimeKey, Elapsed);
        PlayerPrefs.Save();
    }

    public static string Format(float seconds)
    {
        int hundredths = (int)(seconds * 100f);
        return $"{hundredths / 6000:00}:{hundredths / 100 % 60:00}.{hundredths % 100:00}";
    }
}
