using System;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // Idle → Chase → Windup → Attack → Recover → Chase (design, seção 6).
    [RequireComponent(typeof(Rigidbody2D))]
    public class MonkBrain : MonoBehaviour, IDamageable, IHealthView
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
        [SerializeField] Coin coinPrefab;
        // As moedas se espalham um pouco em volta do corpo, para se ver quantas caíram.
        [SerializeField] float coinSpread = 0.3f;

        Rigidbody2D rb;
        Transform target;
        Health health;
        // Opcional: sem ele o monge luta igual, só sem flash, fumaça e som.
        HitFeedback feedback;
        Vector2 knockback;
        float knockbackEndsAt = float.NegativeInfinity;
        float vanishAt = float.PositiveInfinity;

        State state;
        float stateEndsAt;
        Vector2 attackDirection;
        Direction facing = Direction.Down;
        string playingState;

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
            feedback = FindAnyObjectByType<HitFeedback>();
            // Sem invulnerabilidade: cada golpe do combo do ninja conta.
            health = new Health(stats.maxHealth, 0f);
            health.Died += () => Died?.Invoke();
        }

        void Update()
        {
            float now = Time.time;

            if (state == State.Dead)
            {
                // Com fumaça, some quando ela acaba; sem HitFeedback, quando o quadro de morte termina.
                var death = animator.GetCurrentAnimatorStateInfo(0);
                bool deathOver = death.IsName(CharacterAnimation.Death) && death.normalizedTime >= 1f;
                if (now >= vanishAt || (feedback == null && deathOver))
                    gameObject.SetActive(false);
                return;
            }

            Vector2 toTarget = target.position - transform.position;
            body.color = state == State.Windup && Mathf.Repeat(now, blinkInterval * 2f) < blinkInterval ? windupTint : Color.white;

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
                    }
                    break;

                case State.Windup:
                    if (now >= stateEndsAt)
                    {
                        // Attack dura um quadro: o golpe acerta na hora e o Recover segura a pose de ataque.
                        slash.Swing(attackDirection, stats.slashRadius, stats.slashAngle, stats.damage);
                        if (feedback != null)
                            feedback.Play(Sfx.Swing);
                        Enter(State.Recover, stats.recoverDuration);
                    }
                    break;

                case State.Recover:
                    if (now >= stateEndsAt)
                        state = State.Chase;
                    break;
            }

            // Do aviso ao fim do golpe o monge olha para onde vai bater, mesmo que o ninja já tenha saído dali.
            bool attacking = state == State.Windup || state == State.Recover;
            var look = attacking ? attackDirection : toTarget;
            facing = Facing.FromVector(look.x, look.y, facing);
            var action = state == State.Recover ? CharacterAction.Attack
                : state == State.Chase ? CharacterAction.Walk
                : CharacterAction.Idle;
            Play(CharacterAnimation.State(action, facing));
        }

        void FixedUpdate()
        {
            // O empurrão vence qualquer estado: é o que faz o golpe do ninja pesar (design, seção 4).
            if (Time.time < knockbackEndsAt)
                rb.linearVelocity = knockback;
            else
                rb.linearVelocity = state == State.Chase
                    ? ((Vector2)(target.position - transform.position)).normalized * stats.moveSpeed
                    : Vector2.zero;
        }

        public void TakeDamage(int amount, Vector2 direction, float knockbackScale = 1f)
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
                rb.linearVelocity = Vector2.zero;
                knockbackEndsAt = float.NegativeInfinity;
                Play(CharacterAnimation.Death);
                DropCoins();
                if (feedback != null)
                {
                    feedback.Play(Sfx.Death);
                    vanishAt = Time.time + feedback.SpawnSmoke(transform.position);
                }
                return;
            }

            knockback = direction.normalized * stats.knockbackSpeed * knockbackScale;
            knockbackEndsAt = Time.time + stats.knockbackDuration;
            if (feedback != null)
                feedback.Flash(body);

            // Golpe não interrompe o ataque do monge: parado, ele passa a perseguir quem bateu.
            if (state == State.Idle)
                state = State.Chase;
        }

        // Filhas da sala: somem com ela, como o monge.
        void DropCoins()
        {
            if (coinPrefab == null)
                return;
            for (int i = 0; i < stats.coins; i++)
                Instantiate(coinPrefab, (Vector2)transform.position + UnityEngine.Random.insideUnitCircle * coinSpread, Quaternion.identity, transform.parent);
        }

        void Enter(State next, float duration)
        {
            state = next;
            stateEndsAt = Time.time + duration;
        }

        void Play(string animState)
        {
            if (animState == playingState)
                return;

            playingState = animState;
            animator.Play(animState, 0, 0f);
        }
    }
}
