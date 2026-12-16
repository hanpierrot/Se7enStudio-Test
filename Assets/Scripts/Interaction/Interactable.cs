using System.Collections.Generic;
using UnityEngine;

/// <summary>Vật thể tương tác được, dùng một lần.</summary>
public abstract class Interactable : MonoBehaviour
{
    static readonly List<Interactable> active = new List<Interactable>();
    public static IReadOnlyList<Interactable> Active => active;

    [SerializeField, Tooltip("Dời icon so với tâm vật thể (world)")] Vector3 promptOffset;

    Bounds bounds;

    public bool IsUsed { get; private set; }
    public Vector3 Center => bounds.center;
    public Vector3 PromptPosition => bounds.center + promptOffset;

    protected virtual void Awake()
    {
        // Lấy theo khung bao của mesh vì pivot của nhiều mesh nằm ở gốc tọa độ
        var renderers = GetComponentsInChildren<Renderer>();
        bounds = renderers.Length > 0 ? renderers[0].bounds : new Bounds(transform.position, Vector3.zero);
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
    }

    protected virtual void OnEnable() => active.Add(this);
    protected virtual void OnDisable() => active.Remove(this);

    public float DistanceFrom(Vector3 point) => Mathf.Sqrt(bounds.SqrDistance(point));

    public void Interact(Vector3 userPosition)
    {
        if (IsUsed) return;
        IsUsed = true;
        OnInteract(userPosition);
    }

    protected abstract void OnInteract(Vector3 userPosition);

    protected Bounds WorldBounds => bounds;
}
