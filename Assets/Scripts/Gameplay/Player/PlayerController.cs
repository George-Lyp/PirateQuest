using PirateQuest.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PirateQuest.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("移动")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpForce = 12f;

        [Header("地面检测")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.12f;
        [SerializeField] private LayerMask groundLayer;

        [Header("材质")]
        public PhysicsMaterial2D wall;
        public PhysicsMaterial2D normal;

        [Header("调试")]
        [SerializeField] private bool drawGroundGizmo = true;

        [Header("跳跃手感")]
        [SerializeField] private float coyoteTime = 0.1f;
        [SerializeField] private float jumpBufferTime = 0.1f;
        [Range(0.1f, 1f)]
        [SerializeField] private float jumpCutMultiplier = 0.5f;

        [Header("冲刺")]
        [SerializeField] private float dashSpeed = 20f;
        [SerializeField] private float dashDuration = 0.15f;
        [SerializeField] private float dashCooldown = 0.6f;
        [SerializeField] private DashAfterimage afterimage;

        private float lastGroundedTime = -1f;
        private float jumpBufferedUntil = -1f;
        private bool isJumping;
        private bool jumpCutRequested;

        private float dashDirection;
        private float dashEndTime;
        private float lastDashTime = -99f;
        private bool dashUsedInAir;

        private Rigidbody2D rb;
        private CapsuleCollider2D coll;
        private Animator animator;
        private SpriteRenderer spriteRenderer;

        private readonly PlayerStateMachine stateMachine = new PlayerStateMachine();

        private float moveInput;
        private bool jumpRequested;
        private bool isGrounded;

        public bool IsGrounded => isGrounded;
        public PlayerStateMachine StateMachine => stateMachine;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            coll = GetComponent<CapsuleCollider2D>();
        }

        private void Update()
        {
            UpdateAnimator();
            FaceMoveDirection();
        }

        private void FixedUpdate()
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
            coll.sharedMaterial = isGrounded ? normal : wall;

            switch (stateMachine.Current)
            {
                case PlayerState.Dash:
                    rb.velocity = new Vector2(dashDirection * dashSpeed, 0f);
                    if (Time.time >= dashEndTime)
                    {
                        EndDash();
                    }
                    break;
                case PlayerState.Attack:
                    rb.velocity = new Vector2(isGrounded ? 0f : rb.velocity.x, rb.velocity.y);
                    break;
                case PlayerState.Hurt:
                    break;
                case PlayerState.Dead:
                    break;
                default:
                    rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
                    break;
            }

            if (isGrounded)
            {
                lastGroundedTime = Time.time;
                dashUsedInAir = false;
            }

            bool canJump = isGrounded || Time.time - lastGroundedTime <= coyoteTime;
            if (Time.time <= jumpBufferedUntil && canJump && !isJumping && CanAct())
            {
                jumpBufferedUntil = 0f;
                isJumping = true;
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                AudioManager.Play(SfxId.Jump);
            }

            if (jumpCutRequested)
            {
                jumpCutRequested = false;
                if (isJumping && rb.velocity.y > 0f)
                {
                    rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * jumpCutMultiplier);
                }
                isJumping = false;
            }

            if (rb.velocity.y <= 0f)
            {
                isJumping = false;
            }

            stateMachine.Tick(Time.fixedDeltaTime, isGrounded, rb.velocity.x, rb.velocity.y);

            bool dashing = stateMachine.Current == PlayerState.Dash;
            if (afterimage != null)
            {
                afterimage.SetEmitting(dashing);
            }
            animator.speed = dashing ? 0f : 1f;
        }

        private bool CanAct()
        {
            return stateMachine.Current != PlayerState.Attack
                && stateMachine.Current != PlayerState.Dash
                && stateMachine.Current != PlayerState.Hurt
                && stateMachine.Current != PlayerState.Dead;
        }

        private void UpdateAnimator()
        {
            if (stateMachine.Current == PlayerState.Dash)
            {
                return;
            }

            animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetFloat("VerticalVelocity", rb.velocity.y);
        }

        private void FaceMoveDirection()
        {
            if (!CanAct())
            {
                return;
            }

            if (Mathf.Abs(moveInput) < 0.01f)
            {
                return;
            }

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(moveInput) * Mathf.Abs(scale.x);
            transform.localScale = scale;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            moveInput = context.ReadValue<Vector2>().x;
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (!CanAct())
            {
                return;
            }

            if (context.started || context.performed)
            {
                jumpBufferedUntil = Time.time + jumpBufferTime;
            }
            else if (context.canceled)
            {
                jumpCutRequested = true;
            }
        }

        public void OnDash(InputAction.CallbackContext context)
        {
            if (!context.performed)
            {
                return;
            }

            if (!CanDash())
            {
                return;
            }

            StartDash();
        }

        private bool CanDash()
        {
            if (GameManager.Instance == null || !GameManager.Instance.DashUnlocked)
            {
                return false;
            }

            if (!CanAct())
            {
                return false;
            }

            if (Time.time < lastDashTime + dashCooldown)
            {
                return false;
            }

            if (!isGrounded && dashUsedInAir)
            {
                return false;
            }

            return true;
        }

        private void StartDash()
        {
            AudioManager.Play(SfxId.Dash);
            dashDirection = Mathf.Abs(moveInput) > 0.1f
                ? Mathf.Sign(moveInput)
                : Mathf.Sign(transform.localScale.x);

            lastDashTime = Time.time;
            dashEndTime = Time.time + dashDuration;

            if (!isGrounded)
            {
                dashUsedInAir = true;
            }

            stateMachine.TryChange(PlayerState.Dash);
            rb.velocity = new Vector2(dashDirection * dashSpeed, 0f);
        }

        private void EndDash()
        {
            stateMachine.TryChange(isGrounded ? PlayerState.Idle : PlayerState.Fall);
            rb.velocity = new Vector2(0f, rb.velocity.y);
        }

        private void OnDrawGizmosSelected()
        {
            if (!drawGroundGizmo)
            {
                return;
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}
