using System;
using UnityEngine;

/// <summary>Các chỉ số cần cân chỉnh. Chỉ đọc lúc chạy, chỉnh trong Inspector.</summary>
[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/Game Config")]
public class GameConfig : ScriptableObject
{
    [SerializeField] MovementSettings movement = new MovementSettings();
    [SerializeField] JumpSettings jump = new JumpSettings();
    [SerializeField] CameraSettings camera = new CameraSettings();
    [SerializeField] InteractionSettings interaction = new InteractionSettings();
    [SerializeField] TrapSettings traps = new TrapSettings();
    [SerializeField] FlowSettings flow = new FlowSettings();

    public MovementSettings Movement => movement;
    public JumpSettings Jump => jump;
    public CameraSettings Camera => camera;
    public InteractionSettings Interaction => interaction;
    public TrapSettings Traps => traps;
    public FlowSettings Flow => flow;

    [Serializable]
    public class MovementSettings
    {
        [SerializeField, Min(0f)] float runSpeed = 6f;
        [SerializeField, Min(0f), Tooltip("Độ/giây")] float turnSpeed = 720f;

        public float RunSpeed => runSpeed;
        public float TurnSpeed => turnSpeed;
    }

    [Serializable]
    public class JumpSettings
    {
        [SerializeField, Min(0f)] float height = 1.6f;
        [SerializeField, Tooltip("Số âm")] float gravity = -25f;
        [SerializeField, Min(0f), Tooltip("Vẫn nhảy được trong khoảng này sau khi rời mép")]
        float coyoteTime = 0.1f;

        public float Height => height;
        public float Gravity => gravity;
        public float CoyoteTime => coyoteTime;
    }

    [Serializable]
    public class CameraSettings
    {
        [SerializeField, Min(0f)] float distance = 6f;
        [SerializeField, Tooltip("Độ cao điểm nhìn so với chân nhân vật")] float pivotHeight = 1.8f;
        [SerializeField, Min(0f)] float mouseSensitivity = 3f;
        [SerializeField] float minPitch = -20f;
        [SerializeField] float maxPitch = 60f;
        [SerializeField, Min(0f), Tooltip("Bán kính chống xuyên tường")] float collisionRadius = 0.25f;
        [SerializeField, Min(0f), Tooltip("Tốc độ lùi ra sau khi hết bị che")] float zoomOutSpeed = 8f;
        [SerializeField, Min(0f), Tooltip("Độ rung khi gỗ đổ, thanh rụng")] float shakeStrength = 0.15f;
        [SerializeField, Min(0f)] float shakeDuration = 0.3f;

        public float Distance => distance;
        public float PivotHeight => pivotHeight;
        public float MouseSensitivity => mouseSensitivity;
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;
        public float CollisionRadius => collisionRadius;
        public float ZoomOutSpeed => zoomOutSpeed;
        public float ShakeStrength => shakeStrength;
        public float ShakeDuration => shakeDuration;
    }

    [Serializable]
    public class InteractionSettings
    {
        [SerializeField, Min(0f), Tooltip("Tính từ tâm thân người đến khung bao vật thể")] float range = 1.2f;
        [SerializeField, Min(0f), Tooltip("Thời gian khóa điều khiển khi tương tác")] float lockDuration = 0.8f;
        [SerializeField, Min(0f), Tooltip("Vật phản ứng sau khoảng này")] float effectDelay = 0.35f;
        [SerializeField, Range(0f, 120f)] float doorAngle = 90f;
        [SerializeField, Min(0f)] float doorDuration = 0.6f;
        [SerializeField, Min(0f)] float buttonPressDuration = 0.15f;
        [SerializeField, Min(0f)] float platformDuration = 0.6f;
        [SerializeField, Min(0f), Tooltip("Khoảng cách thời gian giữa các platform")] float platformStagger = 0.25f;

        public float Range => range;
        public float LockDuration => lockDuration;
        public float EffectDelay => effectDelay;
        public float DoorAngle => doorAngle;
        public float DoorDuration => doorDuration;
        public float ButtonPressDuration => buttonPressDuration;
        public float PlatformDuration => platformDuration;
        public float PlatformStagger => platformStagger;
    }

    [Serializable]
    public class TrapSettings
    {
        [SerializeField, Min(0f), Tooltip("Nới vùng phát hiện của thanh gỗ, lớn thì đổ sớm hơn")]
        float plankTriggerMargin = 1.2f;
        [SerializeField, Min(0f), Tooltip("Thời gian rung trước khi đổ")] float plankDelay = 0.35f;
        [SerializeField, Min(0f)] float plankFallDuration = 0.45f;
        [SerializeField, Min(0f), Tooltip("Thời gian rung trước khi rụng")] float crumbleDelay = 0.2f;
        [SerializeField, Min(0f)] float shakeAmplitude = 0.05f;

        public float PlankTriggerMargin => plankTriggerMargin;
        public float PlankDelay => plankDelay;
        public float PlankFallDuration => plankFallDuration;
        public float CrumbleDelay => crumbleDelay;
        public float ShakeAmplitude => shakeAmplitude;
    }

    [Serializable]
    public class FlowSettings
    {
        [SerializeField, Min(0f), Tooltip("Chờ trước khi hiện bảng khi chết")] float deathPanelDelay = 1.2f;
        [SerializeField, Min(0f), Tooltip("Thời gian mỗi lần fade")] float fadeDuration = 0.35f;

        public float DeathPanelDelay => deathPanelDelay;
        public float FadeDuration => fadeDuration;
    }
}
