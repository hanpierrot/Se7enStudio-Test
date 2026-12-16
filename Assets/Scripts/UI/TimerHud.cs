using UnityEngine;
using UnityEngine.UI;

public class TimerHud : MonoBehaviour
{
    [SerializeField] private Text label;

    private void Start()
    {
        if (label != null && GameManager.Instance != null) return;
        Debug.LogError("TimerHud cần Label và GameManager.", this);
        enabled = false;
    }

    private void Update() => label.text = RunTimer.Format(GameManager.Instance.Timer.Elapsed);
}
