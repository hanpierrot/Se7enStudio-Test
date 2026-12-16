using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, Dead, Won }

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    [SerializeField] private GameConfig config;

    public static GameManager Instance { get; private set; }
    public GameConfig Config => config;
    public GameState State { get; private set; } = GameState.Playing;
    public event Action<GameState> StateChanged;

    public RunTimer Timer { get; private set; }

    private ScreenFader fader;
    private bool reloading;
    private float FadeDuration => config != null ? config.Flow.FadeDuration : 0f;

    public bool EndGame(GameState result)
    {
        if (State != GameState.Playing) return false;
        State = result;
        StateChanged?.Invoke(result);
        return true;
    }

    public void ReloadScene()
    {
        if (reloading) return;
        reloading = true;
        fader.FadeOut(FadeDuration, () => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Có nhiều hơn một GameManager trong scene.", this);
            Destroy(this);
            return;
        }

        Instance = this;
        if (config == null) Debug.LogError("GameManager chưa được gán GameConfig.", this);
        fader = gameObject.AddComponent<ScreenFader>();
        Timer = gameObject.AddComponent<RunTimer>();
    }

    private void Start() => fader.FadeIn(FadeDuration);

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
