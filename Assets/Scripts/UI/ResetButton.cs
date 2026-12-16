using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ResetButton : MonoBehaviour
{
    void Awake() => GetComponent<Button>().onClick.AddListener(() => GameManager.Instance.ReloadScene());
}
