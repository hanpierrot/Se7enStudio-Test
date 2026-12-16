using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    // Lực ép xuống nhỏ để CharacterController luôn chạm đất
    const float GroundStickVelocity = -4f;

    static readonly int SpeedParam = Animator.StringToHash("Speed");
    static readonly int GroundedParam = Animator.StringToHash("Grounded");
    static readonly int InteractParam = Animator.StringToHash("Interact");
    static readonly int DieParam = Animator.StringToHash("Die");

    [SerializeField, Tooltip("Animator trên model Char9 (object con)")] Animator animator;
    [SerializeField, Tooltip("Để trống sẽ dùng Main Camera")] Transform cameraTransform;

    CharacterController body;
    GameConfig config;
    float verticalVelocity;
    float coyoteTimer;
    float lockTimer;
    Vector3 lockFacing;
    bool controlEnabled = true;

    public bool IsAlive { get; private set; } = true;
    /// <summary>Còn được điều khiển (chưa chết, chưa về đích).</summary>
    public bool CanAct => controlEnabled;

    public bool IsGrounded => coyoteTimer > 0f;
    bool IsLocked => !controlEnabled || lockTimer > 0f;

    public void Die()
    {
        if (!GameManager.Instance.EndGame(GameState.Dead)) return;
        IsAlive = false;
        StopControl();
        if (animator != null) animator.SetTrigger(DieParam);
    }

    public void Finish()
    {
        if (GameManager.Instance.EndGame(GameState.Won)) StopControl();
    }

    // Vẫn chạy Update để trọng lực tiếp tục kéo xuống
    void StopControl()
    {
        controlEnabled = false;
        lockFacing = Vector3.zero;
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!IsAlive || hit.normal.y < 0.5f) return; // chỉ tính khi đạp lên
        var platform = hit.collider.GetComponentInParent<CrumblingPlatform>();
        if (platform != null) platform.Step();
    }

    /// <summary>Quay về điểm tương tác, chạy animation và khóa điều khiển trong một lúc.</summary>
    public void PlayInteract(Vector3 lookAt, float duration)
    {
        lockTimer = duration;
        lockFacing = Vector3.ProjectOnPlane(lookAt - transform.position, Vector3.up).normalized;
        if (animator != null) animator.SetTrigger(InteractParam);
    }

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
        lockTimer -= Time.deltaTime;
        Vector3 direction = IsLocked ? Vector3.zero : ReadMoveDirection();
        Turn(IsLocked ? lockFacing : direction);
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

        if (!IsLocked && coyoteTimer > 0f && Input.GetButtonDown("Jump"))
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
