using PirateQuest.Gameplay.Combat;
using UnityEngine;

namespace PirateQuest.Gameplay.Enemies
{
    public sealed class Crabby : EnemyBase
    {
        [Header("移动")]
        [SerializeField] private float moveSpeed = 1.5f;

        [Header("地面检测")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundRadius = 0.12f;
        [SerializeField] private LayerMask groundLayer;

        [Header("攻击")]
        [SerializeField] private float attackRange = 1.1f;
        [SerializeField] private float windupTime = 0.5f;
        [SerializeField] private float attackTotalTime = 0.5f;
        [SerializeField] private float recoverTime = 0.6f;
        [SerializeField] private float attackCooldown = 2.5f;
        [SerializeField] private Collider2D attackHitbox;
        [SerializeField] private Collider2D bodyHitbox;

        private float nextAttackTime;

        protected override string StatePrefix => "Crabby_";

        protected override void Awake()
        {
            base.Awake();
            ChangeState(EnemyState.Idle);
            attackHitbox.enabled = false;
            animator.Play(StatePrefix + "Idle");
        }

        protected override bool IsGrounded()
        {
            return Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
        }

        protected override void Tick()
        {
            switch (state)
            {
                case EnemyState.Idle:
                    TickIdle();
                    break;
                case EnemyState.Chase:
                    TickChase();
                    break;
                case EnemyState.Windup:
                    TickWindup();
                    break;
                case EnemyState.Attack:
                    TickAttack();
                    break;
                case EnemyState.Recover:
                    TickRecover();
                    break;
                case EnemyState.Hurt:
                    TickHurt();
                    break;
            }
        }

        private void TickIdle()
        {
            SetVelocityX(0f);

            if (player != null)
            {
                ChangeState(EnemyState.Chase);
            }
        }

        private void TickChase()
        {
            if (player == null)
            {
                ChangeState(EnemyState.Idle);
                SetVelocityX(0f);
                return;
            }

            float dx = player.position.x - transform.position.x;
            FaceDirection(dx);

            if (Time.time >= nextAttackTime && Mathf.Abs(dx) <= attackRange)
            {
                EnterWindup();
                return;
            }

            SetVelocityX(Mathf.Sign(dx) * moveSpeed);
        }

        private void EnterWindup()
        {
            ChangeState(EnemyState.Windup);
            animator.Play(StatePrefix + "Windup");
            SetVelocityX(0f);
        }

        private void TickWindup()
        {
            SetVelocityX(0f);

            if (stateTime >= windupTime)
            {
                ChangeState(EnemyState.Attack);
                animator.Play(StatePrefix + "Attack");
                attackHitbox.enabled = true;
            }
        }

        private void TickAttack()
        {
            SetVelocityX(0f);

            if (stateTime >= attackTotalTime)
            {
                ChangeState(EnemyState.Recover);
            }
        }

        public void OnAttackHitboxOpen()
        {
            if (state != EnemyState.Attack)
            {
                return;
            }

            attackHitbox.enabled = true;
        }

        public void OnAttackHitboxClose()
        {
            attackHitbox.enabled = false;
        }
        private void TickRecover()
        {
            if (stateTime >= recoverTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                ChangeState(player != null ? EnemyState.Chase : EnemyState.Idle);
                animator.CrossFade(StatePrefix + "Idle", 0.05f);
            }
        }

        private void TickHurt()
        {
            if (stateTime >= hurtTime)
            {
                ChangeState(player != null ? EnemyState.Chase : EnemyState.Idle);
                animator.CrossFade(StatePrefix + "Idle", 0.05f);
            }
        }

        protected override void EnterHurt(Vector2 sourcePosition)
        {
            base.EnterHurt(sourcePosition);
            attackHitbox.enabled = false;
        }

        protected override void Die()
        {
            attackHitbox.enabled = false;
            bodyHitbox.enabled = false;
            base.Die();
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectRadius);

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
