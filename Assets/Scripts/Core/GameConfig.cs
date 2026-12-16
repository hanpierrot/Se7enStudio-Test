using System;
using UnityEngine;

/// <summary>Các chỉ số cần cân chỉnh. Chỉ đọc lúc chạy, chỉnh trong Inspector.</summary>
[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/Game Config")]
public class GameConfig : ScriptableObject
{
    [SerializeField] MovementSettings movement = new MovementSettings();
    [SerializeField] JumpSettings jump = new JumpSettings();
    [SerializeField] CameraSettings camera = new CameraSettings();

    public MovementSettings Movement => movement;
    public JumpSettings Jump => jump;
    public CameraSettings Camera => camera;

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

        public float Distance => distance;
        public float PivotHeight => pivotHeight;
        public float MouseSensitivity => mouseSensitivity;
        public float MinPitch => minPitch;
        public float MaxPitch => maxPitch;
        public float CollisionRadius => collisionRadius;
        public float ZoomOutSpeed => zoomOutSpeed;
    }
}
