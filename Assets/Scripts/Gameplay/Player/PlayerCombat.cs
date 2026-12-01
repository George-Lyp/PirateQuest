using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PirateQuest.Gameplay.Player
{
    public sealed class PlayerCombat : MonoBehaviour
    {
        private const float RunThreshold = 0.1f;
        [Header("动画")]
        [SerializeField] private string[] attackStateNames = { "Player_Attack1", "Player_Attack2", "Player_Attack3" };
        [SerializeField] private string idleStateName = "Player_Idle(ws)";
        [SerializeField] private string runStateName = "Player_Run(ws)";
        [SerializeField] private float stateBlendTime = 0.05f;
        [Header("连段")]
        [SerializeField] private float comboGraceWindow = 0.45f;
        [Header("碰撞箱")]
        [SerializeField] private PlayerAttackHitbox[] hitboxes;
        private Animator animator;
        private Rigidbody2D rb;
        private PlayerController playerController;
        private int comboIndex;
        private bool attackBuffered;
        private float comboGraceUntil;
        private bool isAttacking;
        public bool IsAttacking => isAttacking;
        private void Awake()
        {
            animator = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
            playerController = GetComponent<PlayerController>();
        }
        private void Update()
        {
            if (comboIndex == 0)
            {
                return;
            }
            if (playerController.StateMachine.Current == PlayerState.Attack)
            {
                return;
            }
            if (Time.time > comboGraceUntil)
            {
                comboIndex = 0;
            }
        }
        public void OnAttack(InputAction.CallbackContext context)
        {
            if (!context.performed)
            {
                return;
            }
            PlayerState currentState = playerController.StateMachine.Current;
            if (currentState == PlayerState.Hurt || currentState == PlayerState.Dead)
            {
                return;
            }
            if (!playerController.IsGrounded)
            {
                return;
            }
            if (currentState == PlayerState.Attack)
            {
                attackBuffered = true;
                return;
            }
            if (comboIndex > 0 && comboIndex < attackStateNames.Length && Time.time <= comboGraceUntil)
            {
                StartAttack(comboIndex + 1);
                return;
            }
            StartAttack(1);
        }
        private void StartAttack(int index)
        {
            comboIndex = index;
            attackBuffered = false;
            comboGraceUntil = 0f;
            isAttacking = true;
            CloseAllHitboxes();
            playerController.StateMachine.TryChange(PlayerState.Attack);
            animator.Play(attackStateNames[index - 1], 0, 0f);
        }
        private void OnHitboxOpen(int segment)
        {
            CloseAllHitboxes();
            int index = segment - 1;
            if (index < 0 || index >= hitboxes.Length)
            {
                return;
            }
            hitboxes[index].Open();
        }
        private void OnHitBoxClose()
        {
            CloseAllHitboxes();
        }
        private void OnAttackEnd()
        {
            CloseAllHitboxes();
            if (attackBuffered && comboIndex < attackStateNames.Length)
            {
                StartAttack(comboIndex + 1);
                return;
            }
            EndAttack();
        }
        private void CloseAllHitboxes()
        {
            foreach (PlayerAttackHitbox hitbox in hitboxes)
            {
                hitbox.Close();
            }
        }
        public void CancelAttack()
        {
            comboIndex = 0;
            attackBuffered = false;
            comboGraceUntil = 0f;
            isAttacking = false;
            CloseAllHitboxes();
        }
        private void EndAttack()
        {
            attackBuffered = false;
            isAttacking = false;
            comboGraceUntil = Time.time + comboGraceWindow;
            playerController.StateMachine.TryChange(PlayerState.Idle);
            bool isMoving = Mathf.Abs(rb.velocity.x) > RunThreshold;
            string nextState = (isMoving && playerController.IsGrounded) ? runStateName : idleStateName;
            animator.CrossFade(nextState, stateBlendTime);
        }
    }
}
