using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private const float GroundStickVelocity = -4f;

    private static readonly int SpeedParam = Animator.StringToHash("Speed");
    private static readonly int GroundedParam = Animator.StringToHash("Grounded");
    private static readonly int InteractParam = Animator.StringToHash("Interact");
    private static readonly int DieParam = Animator.StringToHash("Die");

    [SerializeField, Tooltip("Animator trên model Char9 (object con)")] private Animator animator;
    [SerializeField, Tooltip("Để trống sẽ dùng Main Camera")] private Transform cameraTransform;

    private CharacterController body;
    private GameConfig config;
    private float verticalVelocity;
    private float coyoteTimer;
    private float lockTimer;
    private Vector3 lockFacing;
    private bool controlEnabled = true;

    public bool IsAlive { get; private set; } = true;
    public bool CanAct => controlEnabled;

    public bool IsGrounded => coyoteTimer > 0f;
    private bool IsLocked => !controlEnabled || lockTimer > 0f;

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

    private void StopControl()
    {
        controlEnabled = false;
        lockFacing = Vector3.zero;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (!IsAlive || hit.normal.y < 0.5f) return;
        var platform = hit.collider.GetComponentInParent<CrumblingPlatform>();
        if (platform != null) platform.Step();
    }

    public void PlayInteract(Vector3 lookAt, float duration)
    {
        lockTimer = duration;
        lockFacing = Vector3.ProjectOnPlane(lookAt - transform.position, Vector3.up).normalized;
        if (animator != null) animator.SetTrigger(InteractParam);
    }

    private void Awake()
    {
        body = GetComponent<CharacterController>();
        if (animator != null) animator.applyRootMotion = false;
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
    }

    private void Start()
    {
        config = GameManager.Instance != null ? GameManager.Instance.Config : null;
        if (config == null)
        {
            Debug.LogError("PlayerController cần GameManager có GameConfig trong scene.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        lockTimer -= Time.deltaTime;
        Vector3 direction = IsLocked ? Vector3.zero : ReadMoveDirection();
        Turn(IsLocked ? lockFacing : direction);
        UpdateVerticalVelocity();

        Vector3 velocity = direction * config.Movement.RunSpeed + Vector3.up * verticalVelocity;
        CollisionFlags hit = body.Move(velocity * Time.deltaTime);

        if ((hit & CollisionFlags.Above) != 0 && verticalVelocity > 0f) verticalVelocity = 0f;

        UpdateAnimator(direction);
    }

    private Vector3 ReadMoveDirection()
    {
        var input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        input = Vector3.ClampMagnitude(input, 1f);
        float yaw = cameraTransform != null ? cameraTransform.eulerAngles.y : 0f;
        return Quaternion.Euler(0f, yaw, 0f) * input;
    }

    private void Turn(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.01f) return;
        Quaternion target = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, target, config.Movement.TurnSpeed * Time.deltaTime);
    }

    private void UpdateVerticalVelocity()
    {
        var jump = config.Jump;

        if (body.isGrounded && verticalVelocity <= 0f)
        {
            coyoteTimer = jump.CoyoteTime;
            verticalVelocity = GroundStickVelocity;
        }
        else
        {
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

    private void UpdateAnimator(Vector3 direction)
    {
        if (animator == null) return;
        animator.SetFloat(SpeedParam, direction.magnitude);
        animator.SetBool(GroundedParam, body.isGrounded || coyoteTimer > 0f);
    }
}
