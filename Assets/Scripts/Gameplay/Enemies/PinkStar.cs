using PirateQuest.Gameplay.Combat;
using UnityEngine;

namespace PirateQuest.Gameplay.Enemies
{
    public sealed class PinkStar : EnemyBase
    {
        [Header("巡逻")]
        [SerializeField] private float patrolDistance = 3f;
        [SerializeField] private float patrolSpeed = 1.2f;
        [SerializeField] private float wallCheckDistance = 0.3f;
        [SerializeField] private float wallWaitTime = 1.2f;

        [Header("追击")]
        [SerializeField] private float hopSpeedX = 3.5f;
        [SerializeField] private float hopSpeedY = 7f;
        [SerializeField] private float hopInterval = 0.7f;

        [Header("地面检测")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundRadius = 0.12f;
        [SerializeField] private LayerMask groundLayer;

        [Header("攻击")]
        [SerializeField] private float attackRange = 1.2f;
        [SerializeField] private float windupTime = 0.3f;
        [SerializeField] private float attackTotalTime = 0.4f;
        [SerializeField] private float recoverTime = 0.5f;
        [SerializeField] private float attackCooldown = 3f;
        [SerializeField] private Collider2D attackHitbox;
        [SerializeField] private Collider2D bodyHitbox;

        [Header("攻击冲刺")]
        [SerializeField] private float dashSpeed = 8f;
        [SerializeField] private float dashDuration = 0.25f;

        private bool dashFinished;
        private Vector2 spawnPoint;
        private int patrolDirection = 1;
        private float nextHopTime;
        private float nextAttackTime;
        private bool waitingAtWall;
        private float wallWaitUntil;

        protected override string StatePrefix => "PinkStar_";

        protected override void Awake()
        {
            base.Awake();
            spawnPoint = transform.position;
            attackHitbox.enabled = false;
        }

        protected override bool IsGrounded()
        {
            return Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
        }

        protected override void Tick()
        {
            switch (state)
            {
                case EnemyState.Patrol:
                    TickPatrol();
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

        private void TickPatrol()
        {
            if (player != null)
            {
                ChangeState(EnemyState.Chase);
                return;
            }

            if (waitingAtWall)
            {
                if (Time.time < wallWaitUntil)
                {
                    SetVelocityX(0f);
                    return;
                }

                waitingAtWall = false;
                patrolDirection = -patrolDirection;
            }

            if (WallAhead())
            {
                waitingAtWall = true;
                wallWaitUntil = Time.time + wallWaitTime;
                SetVelocityX(0f);
                return;
            }

            if (Mathf.Abs(transform.position.x - spawnPoint.x) > patrolDistance)
            {
                patrolDirection = transform.position.x > spawnPoint.x ? -1 : 1;
            }

            FaceDirection(patrolDirection);
            SetVelocityX(patrolDirection * patrolSpeed);
        }

        private bool WallAhead()
        {
            Vector2 origin = transform.position + Vector3.up * 0.3f;
            RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.right * patrolDirection, wallCheckDistance, groundLayer);
            return hit.collider != null;
        }

        private void TickChase()
        {
            if (player == null)
            {
                ChangeState(EnemyState.Patrol);
                return;
            }

            float dx = player.position.x - transform.position.x;
            FaceDirection(dx);

            if (Time.time >= nextAttackTime && Mathf.Abs(dx) <= attackRange && IsGrounded())
            {
                EnterWindup();
                return;
            }

            if (IsGrounded() && Time.time >= nextHopTime)
            {
                nextHopTime = Time.time + hopInterval;
                rb.velocity = new Vector2(Mathf.Sign(dx) * hopSpeedX, hopSpeedY);
            }
        }

        private void EnterWindup()
        {
            ChangeState(EnemyState.Windup);
            animator.Play(StatePrefix + "Windup");
            SetVelocityX(0f);
        }

        private void TickWindup()
        {
            if (stateTime >= windupTime)
            {
                ChangeState(EnemyState.Attack);
                animator.Play(StatePrefix + "Attack");

                dashFinished = false;
                SetVelocityX(facing * dashSpeed);
            }
        }

        private void TickAttack()
        {
            if (!dashFinished && stateTime >= dashDuration)
            {
                dashFinished = true;
                SetVelocityX(0f);
            }

            attackHitbox.enabled = true;

            if (stateTime >= attackTotalTime)
            {
                attackHitbox.enabled = false;
                SetVelocityX(0f);
                ChangeState(EnemyState.Recover);
            }
        }

        private void TickRecover()
        {
            if (stateTime >= recoverTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                ChangeState(EnemyState.Chase);
                animator.CrossFade(StatePrefix + "Idle", 0.05f);
            }
        }

        private void TickHurt()
        {
            if (stateTime >= hurtTime)
            {
                ChangeState(player != null ? EnemyState.Chase : EnemyState.Patrol);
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
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, groundRadius);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectRadius);

            Gizmos.color = Color.gray;
            Gizmos.DrawWireSphere(transform.position, loseRadius);

            Vector3 center = Application.isPlaying ? (Vector3)spawnPoint : transform.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(center + Vector3.left * patrolDistance, center + Vector3.right * patrolDistance);

            Gizmos.color = Color.red;
            Vector3 wallOrigin = transform.position + Vector3.up * 0.3f;
            Gizmos.DrawLine(wallOrigin, wallOrigin + Vector3.right * patrolDirection * wallCheckDistance);
        }
    }
}
