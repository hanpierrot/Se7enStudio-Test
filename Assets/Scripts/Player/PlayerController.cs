using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    // Lực ép xuống nhỏ để CharacterController luôn chạm đất
    const float GroundStickVelocity = -4f;

    static readonly int SpeedParam = Animator.StringToHash("Speed");
    static readonly int GroundedParam = Animator.StringToHash("Grounded");

    [SerializeField, Tooltip("Animator trên model Char9 (object con)")] Animator animator;
    [SerializeField, Tooltip("Để trống sẽ dùng Main Camera")] Transform cameraTransform;

    CharacterController body;
    GameConfig config;
    float verticalVelocity;
    float coyoteTimer;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        if (animator != null) animator.applyRootMotion = false;
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
    }

    void Start()
    {
        config = GameManager.Instance != null ? GameManager.Instance.Config : null;
        if (config == null)
        {
            Debug.LogError("PlayerController cần GameManager có GameConfig trong scene.", this);
            enabled = false;
        }
    }

    void Update()
    {
        Vector3 direction = ReadMoveDirection();
        Turn(direction);
        UpdateVerticalVelocity();

        Vector3 velocity = direction * config.Movement.RunSpeed + Vector3.up * verticalVelocity;
        CollisionFlags hit = body.Move(velocity * Time.deltaTime);

        // Đụng đầu thì rơi xuống ngay
        if ((hit & CollisionFlags.Above) != 0 && verticalVelocity > 0f) verticalVelocity = 0f;

        UpdateAnimator(direction);
    }

    /// <summary>Hướng WASD trên mặt phẳng ngang, tính theo hướng camera.</summary>
    Vector3 ReadMoveDirection()
    {
        var input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        input = Vector3.ClampMagnitude(input, 1f);
        float yaw = cameraTransform != null ? cameraTransform.eulerAngles.y : 0f;
        return Quaternion.Euler(0f, yaw, 0f) * input;
    }

    void Turn(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.01f) return;
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, target, config.Movement.TurnSpeed * Time.deltaTime);
    }

    void UpdateVerticalVelocity()
    {
        var jump = config.Jump;

        if (body.isGrounded && verticalVelocity <= 0f)
        {
            coyoteTimer = jump.CoyoteTime;
            verticalVelocity = GroundStickVelocity;
        }
        else
        {
            // Vừa bước hụt khỏi mép: bỏ lực ép để không rơi giật xuống
            if (verticalVelocity == GroundStickVelocity) verticalVelocity = 0f;
            coyoteTimer -= Time.deltaTime;
        }

        if (coyoteTimer > 0f && Input.GetButtonDown("Jump"))
        {
            verticalVelocity = Mathf.Sqrt(-2f * jump.Gravity * jump.Height);
            coyoteTimer = 0f;
        }

        verticalVelocity += jump.Gravity * Time.deltaTime;
    }

    void UpdateAnimator(Vector3 direction)
    {
        if (animator == null) return;
        animator.SetFloat(SpeedParam, direction.magnitude);
        // Dùng coyoteTimer để animation không nhấp nháy khi isGrounded chập chờn
        animator.SetBool(GroundedParam, body.isGrounded || coyoteTimer > 0f);
    }
}
