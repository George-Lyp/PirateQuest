using System;
using UnityEngine;
using UnityEngine.InputSystem;
using PirateQuest.Core;

namespace PirateQuest.Gameplay.Player
{
    public sealed class PlayerCombat : MonoBehaviour
    {
        private const float RunThreshold = 0.1f;

        [Header("动画")]
        [SerializeField] private string[] attackStateNames = { "Player_Attack1", "Player_Attack2", "Player_Attack3" };
        [SerializeField] private string airAttackStateName = "Player_AirAttack";
        [SerializeField] private string idleStateName = "Player_Idle(ws)";
        [SerializeField] private string runStateName = "Player_Run(ws)";
        [SerializeField] private string fallStateName = "Player_Fall(ws)";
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

        private bool isAirAttacking;
        private bool airAttackUsed;
        //private float defaultGravityScale;

        public bool IsAttacking => isAttacking;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            rb = GetComponent<Rigidbody2D>();
            playerController = GetComponent<PlayerController>();
            //defaultGravityScale = rb.gravityScale;
        }

        private void Update()
        {
            if (playerController.IsGrounded)
            {
                airAttackUsed = false;
            }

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
                TryStartAirAttack();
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
            AudioManager.Play(SfxId.Attack);
            comboIndex = index;
            attackBuffered = false;
            comboGraceUntil = 0f;
            isAttacking = true;
            CloseAllHitboxes();
            playerController.StateMachine.TryChange(PlayerState.Attack);
            animator.Play(attackStateNames[index - 1], 0, 0f);
        }

        private void TryStartAirAttack()
        {
            AudioManager.Play(SfxId.Attack);
            if (isAirAttacking || airAttackUsed || rb.velocity.y >= 0)
            {
                return;
            }

            PlayerState currentState = playerController.StateMachine.Current;
            if (currentState == PlayerState.Attack || currentState == PlayerState.Hurt || currentState == PlayerState.Dead)
            {
                return;
            }

            isAirAttacking = true;
            airAttackUsed = true;
            isAttacking = true;
            comboIndex = 0;
            attackBuffered = false;
            comboGraceUntil = 0f;
            CloseAllHitboxes();

            //rb.velocity = Vector2.zero;
            //rb.gravityScale = 5f;

            playerController.StateMachine.TryChange(PlayerState.Attack);
            animator.Play(airAttackStateName, 0, 0f);
            animator.SetBool("IsAirAttacking", true);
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

        private void OnAirAttackEnd()
        {
            CloseAllHitboxes();
            EndAirAttack();
        }

        private void EndAirAttack()
        {
            if (!isAirAttacking)
            {
                return;
            }

            isAirAttacking = false;
            isAttacking = false;
            comboIndex = 0;
            attackBuffered = false;
            comboGraceUntil = 0f;
            //rb.gravityScale = defaultGravityScale;

            playerController.StateMachine.TryChange(PlayerState.Idle);

            bool isMoving = Mathf.Abs(rb.velocity.x) > RunThreshold;
            string nextState = playerController.IsGrounded
                ? (isMoving ? runStateName : idleStateName)
                : fallStateName;
            animator.CrossFade(nextState, stateBlendTime);
            animator.SetBool("IsAirAttacking", false);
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
            if (isAirAttacking)
            {
                isAirAttacking = false;
                //rb.gravityScale = defaultGravityScale;
                animator.SetBool("IsAirAttacking", false);
            }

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
