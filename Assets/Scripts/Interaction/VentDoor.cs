using System.Collections;
using UnityEngine;

public class VentDoor : Interactable
{
    protected override void OnInteract(Vector3 userPosition)
    {
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
        StartCoroutine(Open(userPosition));
    }

    private IEnumerator Open(Vector3 userPosition)
    {
        var settings = GameManager.Instance.Config.Interaction;
        Bounds b = WorldBounds;

        Vector3 normal = b.size.x < b.size.z ? Vector3.right : Vector3.forward;
        if (Vector3.Dot(b.center - userPosition, normal) < 0f) normal = -normal;

        Vector3 hinge = b.center + Vector3.up * b.extents.y;
        Vector3 axis = Vector3.Cross(Vector3.down, normal);

        float angle = 0f;
        float speed = settings.DoorAngle / Mathf.Max(0.01f, settings.DoorDuration);
        while (angle < settings.DoorAngle)
        {
            float next = Mathf.MoveTowards(angle, settings.DoorAngle, speed * Time.deltaTime);
            transform.RotateAround(hinge, axis, next - angle);
            angle = next;
            yield return null;
        }
    }
}
