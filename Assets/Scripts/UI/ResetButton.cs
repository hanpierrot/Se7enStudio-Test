using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ResetButton : MonoBehaviour
{
    private void Awake() => GetComponent<Button>().onClick.AddListener(() => GameManager.Instance.ReloadScene());
}
