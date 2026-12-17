using Cinemachine;
using PirateQuest.Core.Combat;
using UnityEngine;

namespace PirateQuest.Gameplay.Enemies
{
    public enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Windup,
        Attack,
        Recover,
        Hurt,
        Dead
    }

    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    {
        [Header("血量")]
        [SerializeField] protected int maxHealth = 60;

        [Header("检测")]
        [SerializeField] protected float detectRadius = 6f;
        [SerializeField] protected float loseRadius = 9f;
        [SerializeField] protected LayerMask playerLayer;

        [Header("受伤")]
        [SerializeField] protected float hurtTime = 0.25f;
        [SerializeField] protected float hurtKnockback = 3f;

        [Header("死亡")]
        [SerializeField] protected float deadHitTime = 0.4f;
        [SerializeField] protected float deadGroundHold = 0.9f;
        [SerializeField] protected CinemachineImpulseSource deathImpulse;

        [Header("外观")]
        [SerializeField] private bool artFacesLeft = true;

        protected Rigidbody2D rb;
        protected Animator animator;
        protected Transform player;
        protected EnemyState state = EnemyState.Patrol;
        protected float stateTime;
        protected int health;
        protected int facing = 1;

        public bool IsDead => state == EnemyState.Dead;
        public int CurrentHealth => health;
        protected virtual string StatePrefix => string.Empty;
        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            health = maxHealth;
        }

        protected virtual void Update()
        {
            stateTime += Time.deltaTime;
            RefreshPlayer();
            animator.SetFloat("Speed", Mathf.Abs(rb.velocity.x));
            animator.SetFloat("VerticalVelocity", rb.velocity.y);
            animator.SetBool("IsGrounded", IsGrounded());
            Tick();
        }

        protected abstract void Tick();
        protected abstract bool IsGrounded();

        protected void ChangeState(EnemyState next)
        {
            state = next;
            stateTime = 0f;
        }

        private void RefreshPlayer()
        {
            if (player != null)
            {
                if (Vector2.Distance(player.position, transform.position) > loseRadius)
                {
                    player = null;
                }
                return;
            }

            Collider2D hit = Physics2D.OverlapCircle(transform.position, detectRadius, playerLayer);
            if (hit != null)
            {
                player = hit.transform;
            }
        }

        public virtual void TakeDamage(int damage, Vector2 sourcePosition)
        {
            if (IsDead || damage <= 0)
            {
                return;
            }

            health = Mathf.Max(health - damage, 0);

            if (health == 0)
            {
                Die();
                return;
            }

            EnterHurt(sourcePosition);
        }

        protected virtual void EnterHurt(Vector2 sourcePosition)
        {
            ChangeState(EnemyState.Hurt);
            animator.Play(StatePrefix + "Hit");

            float direction = Mathf.Sign(transform.position.x - sourcePosition.x);
            rb.velocity = new Vector2(direction * hurtKnockback, rb.velocity.y);
        }

        protected virtual void Die()
        {
            ChangeState(EnemyState.Dead);
            animator.Play(StatePrefix + "DeadHit");
            rb.velocity = new Vector2(0f, rb.velocity.y);

            if (deathImpulse != null)
            {
                deathImpulse.GenerateImpulseWithForce(0.6f);
            }

            Invoke(nameof(PlayDeadGround), deadHitTime);
            Invoke(nameof(FinishDeath), deadHitTime + deadGroundHold);
        }
        private void PlayDeadGround()
        {
            animator.Play(StatePrefix + "DeadGround");
        }

        private void FinishDeath()
        {
            Destroy(gameObject);
        }

        protected void FaceDirection(float direction)
        {
            if (Mathf.Abs(direction) < 0.01f)
            {
                return;
            }

            facing = direction > 0f ? 1 : -1;
            ApplyFacing();
        }

        private void ApplyFacing()
        {
            Vector3 scale = transform.localScale;
            float sign = artFacesLeft ? -facing : facing;
            scale.x = Mathf.Abs(scale.x) * sign;
            transform.localScale = scale;
        }

        protected void SetVelocityX(float speed)
        {
            rb.velocity = new Vector2(speed, rb.velocity.y);
        }
    }
}
