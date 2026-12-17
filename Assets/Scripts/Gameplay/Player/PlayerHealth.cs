using System;
using System.Collections;
using PirateQuest.Core;
using PirateQuest.Core.Combat;
using UnityEngine;

namespace PirateQuest.Gameplay.Player
{
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        private const float KnockbackHoldTime = 0.25f;
        private float knockbackVelocityX;
        private float knockbackUntil;

        public const int MaxHealth = 100;
        private const float InvincibleDuration = 1f;
        private const float KnockbackForceX = 4f;
        private const float HurtLockTime = 0.4f;
        private const float DeathReloadDelay = 1.5f;

        private const string HurtParamName = "IsHurt";
        private const string DeadParamName = "IsDead";

        [Header("死亡")]
        [SerializeField] private float killY = -13f;
        [SerializeField] private string DeadStateName = "Player_Dead";

        [Header("动画")]
        [SerializeField] private string idleStateName = "Player_Idle(ws)";
        [SerializeField] private string runStateName = "Player_Run(ws)";
        [SerializeField] private string HurtStateName = "Player_Hit(ws)";
        [SerializeField] private float stateBlendTime = 0.05f;
        [Header("震屏")]
        [SerializeField] private float hurtShakeForce = 0.5f;
        private Rigidbody2D rb;
        private Animator animator;
        private PlayerController playerController;
        private PlayerCombat playerCombat;

        private int currentHealth = MaxHealth;
        private float invincibleUntil;
        private bool isDead;

        public event Action<int, int> HealthChanged;
        public event Action Died;

        public int CurrentHealth => currentHealth;
        public bool IsDead => isDead;
        public bool IsInvincible => Time.time < invincibleUntil;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            playerController = GetComponent<PlayerController>();
            playerCombat = GetComponent<PlayerCombat>();
        }

        private void Update()
        {
            if (!isDead && transform.position.y < killY)
            {
                Die();
            }
        }
        private void FixedUpdate()
        {
            if (Time.time < knockbackUntil)
            {
                rb.velocity = new Vector2(knockbackVelocityX, rb.velocity.y);
            }
        }

        public void TakeDamage(int damage, Vector2 sourcePosition)
        {
            if (isDead || IsInvincible || damage <= 0)
            {
                return;
            }

            currentHealth = Mathf.Max(currentHealth - damage, 0);
            HealthChanged?.Invoke(currentHealth, MaxHealth);
            invincibleUntil = Time.time + InvincibleDuration;
            CameraShake.Shake(hurtShakeForce);
            AudioManager.Play(SfxId.Hurt);

            if (currentHealth == 0)
            {
                Die();
                return;
            }

            playerCombat.CancelAttack();
            playerController.StateMachine.TryChange(PlayerState.Hurt);
            animator.SetBool(HurtParamName, true);
            animator.Play(HurtStateName, 0, 0f);

            int direction = transform.position.x >= sourcePosition.x ? 1 : -1;
            knockbackVelocityX = direction * KnockbackForceX;
            knockbackUntil = Time.time + KnockbackHoldTime;
            rb.velocity = new Vector2(knockbackVelocityX, rb.velocity.y);

            StartCoroutine(RecoverFromHurt());
        }

        private IEnumerator RecoverFromHurt()
        {
            yield return new WaitForSeconds(HurtLockTime);

            if (isDead)
            {
                yield break;
            }

            float airborneDeadline = Time.time + 1.5f;
            while (!isDead && !playerController.IsGrounded && Time.time < airborneDeadline)
            {
                yield return null;
            }

            animator.SetBool(HurtParamName, false);
            playerController.StateMachine.TryChange(PlayerState.Idle);

            bool isMoving = Mathf.Abs(rb.velocity.x) > 0.1f && playerController.IsGrounded;
            animator.CrossFade(isMoving ? runStateName : idleStateName, stateBlendTime);
        }

        public void Heal(int amount)
        {
            if (isDead || amount <= 0)
            {
                return;
            }

            currentHealth = Mathf.Clamp(currentHealth + amount, 0, MaxHealth);
            HealthChanged?.Invoke(currentHealth, MaxHealth);
        }

        private void Die()
        {
            if (isDead)
            {
                return;
            }
            isDead = true;
            playerCombat.CancelAttack();
            playerController.StateMachine.TryChange(PlayerState.Dead);
            animator.SetBool(HurtParamName, false);
            animator.SetBool(DeadParamName, true);
            rb.velocity = new Vector2(0f, rb.velocity.y);
            animator.Play(DeadStateName, 0, 0f);

            StartCoroutine(NotifyDeathAfterDelay());
        }

        private IEnumerator NotifyDeathAfterDelay()
        {
            yield return new WaitForSecondsRealtime(DeathReloadDelay);
            Died?.Invoke();
        }
    }
}
