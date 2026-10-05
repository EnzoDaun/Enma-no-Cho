using System;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // Idle → Chase → Windup → Attack → Recover → Chase (design, seção 6).
    [RequireComponent(typeof(Rigidbody2D))]
    public class MonkBrain : MonoBehaviour, IDamageable
    {
        enum State { Idle, Chase, Windup, Recover, Dead }

        // Sem este evento a sala não sabe que o monge morreu e a porta nunca abre.
        public event Action Died;
        public int CurrentHealth => health.Current;
        public int MaxHealth => health.Max;

        [SerializeField] EnemyStats stats;
        [SerializeField] SlashArc slash;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer body;
        [SerializeField] Color windupTint = Color.red;
        [SerializeField] float blinkInterval = 0.1f;

        Rigidbody2D rb;
        Transform target;
        Health health;

        State state;
        float stateEndsAt;
        Vector2 attackDirection;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            var player = FindAnyObjectByType<PlayerController>();

            // Sem o asset ou sem o ninja, cada Update estouraria NullReferenceException: um erro só, e o monge fica parado.
            if (stats == null || player == null)
            {
                Debug.LogError($"{name}: MonkBrain sem {(stats == null ? "EnemyStats" : "ninja ativo na cena")}; componente desligado.", this);
                enabled = false;
                return;
            }

            target = player.transform;
            // Sem invulnerabilidade: cada golpe do combo do ninja conta.
            health = new Health(stats.maxHealth, 0f);
            health.Died += () => Died?.Invoke();
        }

        void Update()
        {
            float now = Time.time;

            if (state == State.Dead)
            {
                var death = animator.GetCurrentAnimatorStateInfo(0);
                if (death.IsName("death") && death.normalizedTime >= 1f)
                    gameObject.SetActive(false);
                return;
            }

            Vector2 toTarget = target.position - transform.position;
            body.color = state == State.Windup && Mathf.Repeat(now, blinkInterval * 2f) < blinkInterval ? windupTint : Color.white;
            body.flipX = (state == State.Windup ? attackDirection.x : toTarget.x) < 0f;

            switch (state)
            {
                case State.Idle:
                    if (toTarget.magnitude <= stats.detectRange)
                        state = State.Chase;
                    break;

                case State.Chase:
                    if (toTarget.magnitude <= stats.attackRange)
                    {
                        // A direção trava aqui: o aviso mostra onde o golpe vai cair.
                        attackDirection = toTarget.normalized;
                        slash.Preview(attackDirection, stats.slashRadius, stats.slashAngle);
                        Enter(State.Windup, stats.windupDuration);
                        animator.Play("idle");
                    }
                    break;

                case State.Windup:
                    if (now >= stateEndsAt)
                    {
                        // Attack dura um quadro: o golpe acerta na hora e o Recover cobre a animação 1_atk.
                        slash.Swing(attackDirection, stats.slashRadius, stats.slashAngle, stats.damage);
                        animator.Play("1_atk", 0, 0f);
                        Enter(State.Recover, stats.recoverDuration);
                    }
                    break;

                case State.Recover:
                    if (now >= stateEndsAt)
                        state = State.Chase;
                    break;
            }

            if (state == State.Idle || state == State.Chase)
                PlayLocomotion();
        }

        void FixedUpdate()
        {
            rb.linearVelocity = state == State.Chase
                ? ((Vector2)(target.position - transform.position)).normalized * stats.moveSpeed
                : Vector2.zero;
        }

        public void TakeDamage(int amount)
        {
            // Desligado no Awake, o monge não tem Health; o arco do ninja ainda pode acertá-lo.
            if (!enabled || state == State.Dead)
                return;

            health.TakeDamage(amount, Time.time);

            if (health.IsDead)
            {
                state = State.Dead;
                body.color = Color.white;
                slash.gameObject.SetActive(false);
                foreach (var hitbox in GetComponents<Collider2D>())
                    hitbox.enabled = false;
                animator.Play("death", 0, 0f);
                return;
            }

            // Golpe não interrompe o ataque do monge: só reage quando está parado ou andando.
            if (state == State.Idle || state == State.Chase)
            {
                state = State.Chase;
                animator.Play("take_hit", 0, 0f);
            }
        }

        void Enter(State next, float duration)
        {
            state = next;
            stateEndsAt = Time.time + duration;
        }

        void PlayLocomotion()
        {
            var current = animator.GetCurrentAnimatorStateInfo(0);
            if (!current.loop && current.normalizedTime < 1f)
                return;

            var next = state == State.Chase ? "run" : "idle";
            if (!current.IsName(next))
                animator.Play(next);
        }
    }
}
