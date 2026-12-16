using UnityEngine;

/// <summary>Điểm truy cập chung. Sống theo scene, load lại scene là khởi tạo lại.</summary>
[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    [SerializeField] GameConfig config;

    public static GameManager Instance { get; private set; }
    public GameConfig Config => config;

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
