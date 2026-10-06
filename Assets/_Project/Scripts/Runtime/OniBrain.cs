using System;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // Chefe (design, seção 6): perto, corta; longe, investe. Bater na parede durante a investida o atordoa,
    // e essa é a janela para atacar. Na segunda fase fica vermelho e mais rápido.
    [RequireComponent(typeof(Rigidbody2D))]
    public class OniBrain : MonoBehaviour, IDamageable, IHealthView
    {
        enum State { Chase, SlashWindup, Recover, ChargeWindup, Charging, Stunned, Dead }

        // A morte do Oni abre a Vitória; a vida alimenta a barra da Tarefa 13.
        public event Action Died;
        public int CurrentHealth => health.Current;
        public int MaxHealth => health.Max;

        [SerializeField] OniStats stats;
        [SerializeField] SlashArc slash;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer body;
        [SerializeField] LineRenderer chargeLine;
        [SerializeField] Color phaseTwoTint = new Color(1f, 0.6f, 0.6f);
        [SerializeField] float flashInterval = 0.1f;
        [SerializeField] float phaseTwoBlinkDuration = 1f;
        // Altura do centro do corpo acima dos pés: é dali que o contato da investida é medido.
        [SerializeField] float bodyCenterHeight = 1.2f;

        Rigidbody2D rb;
        Transform target;
        Health health;
        BossPhaseTracker phases;
        // Opcional: sem ele o Oni luta igual, só sem flash, fumaça e som.
        HitFeedback feedback;
        ContactFilter2D playerFilter;
        readonly Collider2D[] contacts = new Collider2D[4];
        int wallLayer;

        State state;
        float stateEndsAt;
        Vector2 lockedDirection;
        float speedMultiplier = 1f;
        float phaseTwoBlinkEndsAt = float.NegativeInfinity;
        float nextFlashAt;
        float vanishAt = float.PositiveInfinity;
        bool contactDone;
        string playingState;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            var player = FindAnyObjectByType<PlayerController>();

            // Sem o asset ou sem o ninja, cada Update estouraria NullReferenceException: um erro só, e o Oni fica parado.
            if (stats == null || player == null)
            {
                Debug.LogError($"{name}: OniBrain sem {(stats == null ? "OniStats" : "ninja ativo na cena")}; componente desligado.", this);
                enabled = false;
                return;
            }

            target = player.transform;
            feedback = FindAnyObjectByType<HitFeedback>();
            // Sem invulnerabilidade: cada golpe do combo do ninja conta.
            health = new Health(stats.maxHealth, 0f);
            health.Died += OnHealthDied;
            phases = new BossPhaseTracker(stats.maxHealth, stats.phaseTwoThreshold);
            phases.EnteredPhaseTwo += EnterPhaseTwo;
            wallLayer = LayerMask.NameToLayer("Wall");
            playerFilter = ContactFilter2D.noFilter;
            playerFilter.SetLayerMask(LayerMask.GetMask("Player"));
            playerFilter.useTriggers = true;
            chargeLine.enabled = false;
        }

        void Update()
        {
            float now = Time.time;

            if (state == State.Dead)
            {
                if (now >= vanishAt)
                    gameObject.SetActive(false);
                return;
            }

            UpdateTint(now);
            Vector2 toTarget = target.position - transform.position;

            switch (state)
            {
                case State.Chase:
                    float distance = toTarget.magnitude;
                    if (distance <= stats.slashRange)
                        StartSlash(toTarget.normalized);
                    else if (distance >= stats.chargeMinDistance)
                        StartCharge(toTarget.normalized);
                    else
                        Play("walk");
                    break;

                case State.SlashWindup:
                    // Clarão: o primeiro quadro do ataque fica parado e pisca branco até o golpe (design, seção 6).
                    if (feedback != null && now >= nextFlashAt)
                    {
                        feedback.Flash(body);
                        nextFlashAt = now + flashInterval;
                    }
                    if (now >= stateEndsAt)
                    {
                        animator.speed = 1f;
                        slash.Swing(lockedDirection, stats.slashRadius, stats.slashAngle, stats.damage);
                        if (feedback != null)
                            feedback.Play(Sfx.Swing);
                        Enter(State.Recover, stats.slashRecover);
                    }
                    break;

                case State.ChargeWindup:
                    if (now >= stateEndsAt)
                    {
                        chargeLine.enabled = false;
                        contactDone = false;
                        Enter(State.Charging, stats.chargeMaxDuration);
                        Play("walk");
                        animator.speed = stats.chargeSpeedMultiplier;
                    }
                    break;

                case State.Charging:
                    if (!contactDone)
                        TryContactDamage();
                    if (now >= stateEndsAt)
                    {
                        animator.speed = 1f;
                        Enter(State.Recover, stats.slashRecover);
                    }
                    break;

                case State.Recover:
                case State.Stunned:
                    if (now >= stateEndsAt)
                        state = State.Chase;
                    break;
            }
        }

        void FixedUpdate()
        {
            if (state == State.Chase)
                rb.linearVelocity = ((Vector2)(target.position - transform.position)).normalized * stats.moveSpeed * speedMultiplier;
            else if (state == State.Charging)
                rb.linearVelocity = lockedDirection * stats.moveSpeed * stats.chargeSpeedMultiplier * speedMultiplier;
            else
                rb.linearVelocity = Vector2.zero;
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            // Parede, pilar ou água do Sanzu (todos na layer Wall) param a investida e abrem a janela de ataque.
            if (state != State.Charging || collision.collider.gameObject.layer != wallLayer)
                return;

            animator.speed = 1f;
            Enter(State.Stunned, stats.stunDuration);
            Play("hit");
        }

        public void TakeDamage(int amount, Vector2 direction)
        {
            // Desligado no Awake, o Oni não tem Health; o arco do ninja ainda pode acertá-lo.
            if (!enabled || state == State.Dead)
                return;

            health.TakeDamage(amount, Time.time);
            if (state == State.Dead)
                return;

            phases.ReportHealth(health.Current);
            // Chefe não é empurrado: só o flash mostra que o golpe entrou.
            if (feedback != null)
                feedback.Flash(body);
        }

        void StartSlash(Vector2 direction)
        {
            lockedDirection = direction;
            Enter(State.SlashWindup, stats.slashWindup);
            Play(Side("attack"));
            animator.speed = 0f;
            nextFlashAt = Time.time;
        }

        void StartCharge(Vector2 direction)
        {
            lockedDirection = direction;
            Enter(State.ChargeWindup, stats.chargeWarning);
            Play(Side("charge"));
            // A linha vai até a primeira parede no caminho: é exatamente por onde ele vai passar.
            Vector2 origin = transform.position;
            var hit = Physics2D.Raycast(origin, direction, 50f, 1 << wallLayer);
            chargeLine.useWorldSpace = true;
            chargeLine.positionCount = 2;
            chargeLine.SetPosition(0, origin);
            chargeLine.SetPosition(1, hit.collider != null ? hit.point : origin + direction * 50f);
            chargeLine.enabled = true;
        }

        void TryContactDamage()
        {
            Vector2 center = (Vector2)transform.position + Vector2.up * bodyCenterHeight;
            int count = Physics2D.OverlapCircle(center, stats.contactRadius, playerFilter, contacts);
            for (int i = 0; i < count; i++)
            {
                var victim = contacts[i].GetComponentInParent<IDamageable>();
                if (victim == null)
                    continue;
                // Uma vez por investida: os dois colliders do ninja não podem contar como dois golpes.
                victim.TakeDamage(stats.damage, lockedDirection);
                contactDone = true;
                return;
            }
        }

        void EnterPhaseTwo()
        {
            speedMultiplier = stats.phaseTwoSpeedMultiplier;
            phaseTwoBlinkEndsAt = Time.time + phaseTwoBlinkDuration;
        }

        void UpdateTint(float now)
        {
            if (phases.Phase == 1)
                body.color = Color.white;
            else if (now < phaseTwoBlinkEndsAt)
                body.color = Mathf.Repeat(now, flashInterval * 2f) < flashInterval ? Color.red : Color.white;
            else
                body.color = phaseTwoTint;
        }

        void OnHealthDied()
        {
            state = State.Dead;
            animator.speed = 1f;
            chargeLine.enabled = false;
            slash.gameObject.SetActive(false);
            foreach (var hitbox in GetComponents<Collider2D>())
                hitbox.enabled = false;
            rb.linearVelocity = Vector2.zero;
            Play("idle");
            vanishAt = Time.time;
            if (feedback != null)
            {
                feedback.Play(Sfx.Death);
                vanishAt += feedback.SpawnSmoke(transform.position);
            }
            Died?.Invoke();
        }

        void Enter(State next, float duration)
        {
            state = next;
            stateEndsAt = Time.time + duration;
        }

        // O GiantRedSamurai só tem ataque e carga para a esquerda e a direita (design, seção 6).
        string Side(string action) => action + (lockedDirection.x < 0f ? "_left" : "_right");

        void Play(string animState)
        {
            if (animState == playingState)
                return;

            playingState = animState;
            animator.Play(animState, 0, 0f);
        }
    }
}
