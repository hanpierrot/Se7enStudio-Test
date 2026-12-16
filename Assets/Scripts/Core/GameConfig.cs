using System;
using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/Game Config")]
public class GameConfig : ScriptableObject
{
    [SerializeField] private MovementSettings movement = new MovementSettings();
    [SerializeField] private JumpSettings jump = new JumpSettings();
    [SerializeField] private CameraSettings camera = new CameraSettings();
    [SerializeField] private InteractionSettings interaction = new InteractionSettings();
    [SerializeField] private TrapSettings traps = new TrapSettings();
    [SerializeField] private FlowSettings flow = new FlowSettings();

    public MovementSettings Movement => movement;
    public JumpSettings Jump => jump;
    public CameraSettings Camera => camera;
    public InteractionSettings Interaction => interaction;
    public TrapSettings Traps => traps;
    public FlowSettings Flow => flow;

    [Serializable]
    public class MovementSettings
    {
        [SerializeField, Min(0f)] private float runSpeed = 6f;
        [SerializeField, Min(0f), Tooltip("Độ/giây")] private float turnSpeed = 720f;

        public float RunSpeed => runSpeed;
        public float TurnSpeed => turnSpeed;
    }

    [Serializable]
    public class JumpSettings
    {
        [SerializeField, Min(0f)] private float height = 1.6f;
        [SerializeField, Tooltip("Số âm")] private float gravity = -25f;
        [SerializeField, Min(0f), Tooltip("Vẫn nhảy được trong khoảng này sau khi rời mép")]
        private float coyoteTime = 0.1f;

        public float Height => height;
        public float Gravity => gravity;
        public float CoyoteTime => coyoteTime;
    }

    [Serializable]
    public class CameraSettings
    {
        [SerializeField, Min(0f)] private float distance = 6f;
        [SerializeField, Tooltip("Độ cao điểm nhìn so với chân nhân vật")] private float pivotHeight = 1.8f;
        [SerializeField, Min(0f)] private float mouseSensitivity = 3f;
        [SerializeField] private float minPitch = -20f;
        [SerializeField] private float maxPitch = 60f;
        [SerializeField, Min(0f), Tooltip("Bán kính chống xuyên tường")] private float collisionRadius = 0.25f;
        [SerializeField, Min(0f), Tooltip("Tốc độ lùi ra sau khi hết bị che")] private float zoomOutSpeed = 8f;
        [SerializeField, Min(0f), Tooltip("Độ rung khi gỗ đổ, thanh rụng")] private float shakeStrength = 0.15f;
        [SerializeField, Min(0f)] private float shakeDuration = 0.3f;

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
        [SerializeField, Min(0f), Tooltip("Tính từ tâm thân người đến khung bao vật thể")] private float range = 1.2f;
        [SerializeField, Min(0f), Tooltip("Thời gian khóa điều khiển khi tương tác")] private float lockDuration = 0.8f;
        [SerializeField, Min(0f), Tooltip("Vật phản ứng sau khoảng này")] private float effectDelay = 0.35f;
        [SerializeField, Range(0f, 120f)] private float doorAngle = 90f;
        [SerializeField, Min(0f)] private float doorDuration = 0.6f;
        [SerializeField, Min(0f)] private float buttonPressDuration = 0.15f;
        [SerializeField, Min(0f)] private float platformDuration = 0.6f;
        [SerializeField, Min(0f), Tooltip("Khoảng cách thời gian giữa các platform")] private float platformStagger = 0.25f;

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
        private float plankTriggerMargin = 1.2f;
        [SerializeField, Min(0f), Tooltip("Thời gian rung trước khi đổ")] private float plankDelay = 0.35f;
        [SerializeField, Min(0f)] private float plankFallDuration = 0.45f;
        [SerializeField, Min(0f), Tooltip("Thời gian rung trước khi rụng")] private float crumbleDelay = 0.2f;
        [SerializeField, Min(0f)] private float shakeAmplitude = 0.05f;

        public float PlankTriggerMargin => plankTriggerMargin;
        public float PlankDelay => plankDelay;
        public float PlankFallDuration => plankFallDuration;
        public float CrumbleDelay => crumbleDelay;
        public float ShakeAmplitude => shakeAmplitude;
    }

    [Serializable]
    public class FlowSettings
    {
        [SerializeField, Min(0f), Tooltip("Chờ trước khi hiện bảng khi chết")] private float deathPanelDelay = 1.2f;
        [SerializeField, Min(0f), Tooltip("Thời gian mỗi lần fade")] private float fadeDuration = 0.35f;

        public float DeathPanelDelay => deathPanelDelay;
        public float FadeDuration => fadeDuration;
    }
}
