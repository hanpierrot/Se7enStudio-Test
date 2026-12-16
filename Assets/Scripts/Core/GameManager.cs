using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Dead, Won }

/// <summary>Điểm truy cập chung. Sống theo scene, load lại scene là khởi tạo lại.</summary>
[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    [SerializeField] GameConfig config;

    public static GameManager Instance { get; private set; }
    public GameConfig Config => config;
    public GameState State { get; private set; } = GameState.Playing;
    public event Action<GameState> StateChanged;

    /// <summary>Kết thúc ván. Chỉ lần đầu có hiệu lực.</summary>
    public bool EndGame(GameState result)
    {
        if (State != GameState.Playing) return false;
        State = result;
        StateChanged?.Invoke(result);
        return true;
    }

    public void ReloadScene() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Có nhiều hơn một GameManager trong scene.", this);
            Destroy(this);
            return;
        }

        Instance = this;
        if (config == null) Debug.LogError("GameManager chưa được gán GameConfig.", this);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
