using UnityEngine;

/// <summary>Đếm giờ một lượt chơi và lưu thời gian tốt nhất. GameManager gắn component này.</summary>
public class RunTimer : MonoBehaviour
{
    const string BestTimeKey = "BestTime";

    bool started;

    public float Elapsed { get; private set; }
    public bool IsNewRecord { get; private set; }
    /// <summary>0 nghĩa là chưa thắng lần nào.</summary>
    public float BestTime => PlayerPrefs.GetFloat(BestTimeKey, 0f);

    void Awake() => GameManager.Instance.StateChanged += OnStateChanged;

    void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;

        // Chỉ bắt đầu đếm khi người chơi bấm di chuyển hoặc nhảy
        if (!started)
            started = Input.GetAxisRaw("Horizontal") != 0f || Input.GetAxisRaw("Vertical") != 0f
                      || Input.GetButtonDown("Jump");

        if (started) Elapsed += Time.deltaTime;
    }

    void OnStateChanged(GameState state)
    {
        if (state != GameState.Won) return;
        float best = BestTime;
        IsNewRecord = best <= 0f || Elapsed < best;
        if (!IsNewRecord) return;
        PlayerPrefs.SetFloat(BestTimeKey, Elapsed);
        PlayerPrefs.Save();
    }

    /// <summary>mm:ss.ff</summary>
    public static string Format(float seconds)
    {
        int hundredths = (int)(seconds * 100f);
        return $"{hundredths / 6000:00}:{hundredths / 100 % 60:00}.{hundredths % 100:00}";
    }
}
