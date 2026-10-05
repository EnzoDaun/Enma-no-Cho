using System;
using Game.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour, IDamageable
    {
        // Sem este evento o GameFlow não sabe da morte, que só tocaria a animação.
        public event Action Died;
        public int CurrentHealth => health.Current;
        public int MaxHealth => health.Max;

        [SerializeField] PlayerStats stats;
        [SerializeField] InputActionAsset actions;
        [SerializeField] SlashArc slash;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer body;
        [SerializeField] float blinkInterval = 0.1f;

        Rigidbody2D rb;
        Camera cam;
        InputActionMap map;
        InputAction move, aim, attack, dash;

        Health health;
        ComboCounter combo;
        Cooldown attackCooldown, dashCooldown;

        Vector2 dashDirection;
        float dashEndsAt = float.NegativeInfinity;
        float hurtEndsAt = float.NegativeInfinity;

        bool IsDashing => Time.time < dashEndsAt;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            cam = Camera.main;

            map = actions.FindActionMap("Player", true);
            move = map.FindAction("Move", true);
            aim = map.FindAction("Aim", true);
            attack = map.FindAction("Attack", true);
            dash = map.FindAction("Dash", true);

            health = new Health(stats.maxHealth, stats.hurtInvulnerability);
            health.Died += () => Died?.Invoke();
            combo = new ComboCounter(stats.comboSteps, stats.comboWindow);
            attackCooldown = new Cooldown(stats.attackCooldown);
            dashCooldown = new Cooldown(stats.dashCooldown);
        }

        void OnEnable() => map.Enable();
        void OnDisable() => map.Disable();

        void Update()
        {
            if (health.IsDead)
                return;

            float now = Time.time;
            var input = move.ReadValue<Vector2>();
            var aimDirection = AimDirection();

            // O corpo só vira para os lados (design, seção 7); o sprite original olha para a direita.
            body.flipX = aimDirection.x < 0f;
            body.enabled = now >= hurtEndsAt || Mathf.Repeat(now, blinkInterval * 2f) < blinkInterval;

            // Locomoção primeiro: um Play de ação no mesmo quadro sobrescreve este.
            PlayLocomotion(input);

            if (dash.WasPressedThisFrame() && !IsDashing && dashCooldown.TryUse(now))
            {
                // Parado, o dash vai para a mira.
                dashDirection = input != Vector2.zero ? input.normalized : aimDirection;
                dashEndsAt = now + stats.dashDuration;
                animator.Play("roll", 0, 0f);
            }
            else if (attack.WasPressedThisFrame() && !IsDashing && attackCooldown.TryUse(now))
            {
                int step = combo.Advance(now);
                slash.Swing(SnapTo8(aimDirection), stats.slashRadius, stats.slashAngle, stats.damage);
                animator.Play(step + "_atk", 0, 0f);
            }
        }

        void FixedUpdate()
        {
            if (health.IsDead)
                rb.linearVelocity = Vector2.zero;
            else if (IsDashing)
                rb.linearVelocity = dashDirection * stats.dashSpeed;
            else
                rb.linearVelocity = move.ReadValue<Vector2>() * stats.moveSpeed;
        }

        public void TakeDamage(int amount)
        {
            if (IsDashing || health.IsDead)
                return;

            int before = health.Current;
            health.TakeDamage(amount, Time.time);
            if (health.Current == before)
                return;

            if (health.IsDead)
            {
                body.enabled = true;
                animator.Play("death", 0, 0f);
                return;
            }

            hurtEndsAt = Time.time + stats.hurtInvulnerability;
            animator.Play("take_hit", 0, 0f);
        }

        void PlayLocomotion(Vector2 input)
        {
            // Golpe, roll e dano tocam até o fim; só depois volta a parado/correr.
            var state = animator.GetCurrentAnimatorStateInfo(0);
            if (!state.loop && state.normalizedTime < 1f)
                return;

            var next = input != Vector2.zero ? "run" : "idle";
            if (!state.IsName(next))
                animator.Play(next);
        }

        Vector2 AimDirection()
        {
            Vector2 mouse = cam.ScreenToWorldPoint(aim.ReadValue<Vector2>());
            var direction = mouse - (Vector2)slash.transform.position;
            return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
        }

        static Vector2 SnapTo8(Vector2 direction)
        {
            float angle = Mathf.Round(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg / 45f) * 45f * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
    }
}
