using System;
using System.Collections;
using PirateQuest.Core.Combat;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PirateQuest.Gameplay.Player
{
    public sealed class PlayerHealth : MonoBehaviour, IDamageable
    {
        public const int MaxHealth = 100;
        private const float InvincibleDuration = 1f;
        private const float KnockbackForceX = 8f;
        private const float HurtLockTime = 0.4f;
        private const float DeathReloadDelay = 3f;
        private const string HurtStateName = "Player_Hit(ws)";
        private const string HurtParamName = "IsHurt";
        [Header("动画")]
        [SerializeField] private string idleStateName = "Player_Idle(ws)";
        [SerializeField] private string runStateName = "Player_Run(ws)";
        [SerializeField] private float stateBlendTime = 0.05f;
        private Rigidbody2D rb;
        private Animator animator;
        private PlayerController playerController;
        private PlayerCombat playerCombat;
        private int currentHealth = MaxHealth;
        private float invincibleUntil;
        private bool isDead;
        public event Action<int, int> HealthChanged;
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
        public void TakeDamage(int damage, Vector2 sourcePosition)
        {
            if (isDead || IsInvincible || damage <= 0)
            {
                return;
            }
            currentHealth = Mathf.Max(currentHealth - damage, 0);
            HealthChanged?.Invoke(currentHealth, MaxHealth);
            invincibleUntil = Time.time + InvincibleDuration;
            if (currentHealth == 0)
            {
                Die();
                return;
            }

            playerCombat.CancelAttack();
            playerController.StateMachine.TryChange(PlayerState.Hurt);
            animator.SetBool(HurtParamName, true);
            animator.Play(HurtStateName, 0, 0f);

            float direction = Mathf.Sign(transform.position.x - sourcePosition.x);
            rb.velocity = new Vector2(direction * KnockbackForceX, rb.velocity.y);
            StartCoroutine(RecoverFromHurt());
        }
        private IEnumerator RecoverFromHurt()
        {
            yield return new WaitForSeconds(HurtLockTime);

            if (isDead)
            {
                yield break;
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
            isDead = true;
            playerCombat.CancelAttack();
            playerController.StateMachine.TryChange(PlayerState.Dead);
            animator.SetBool(HurtParamName, true);
            animator.Play(HurtStateName, 0, 0f);
            rb.velocity = new Vector2(0f, rb.velocity.y);
            StartCoroutine(ReloadAfterDeath());
        }
        private IEnumerator ReloadAfterDeath()
        {
            yield return new WaitForSecondsRealtime(DeathReloadDelay);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
