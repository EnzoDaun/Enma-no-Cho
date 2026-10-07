using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // Chefe (design, seção 6): perto, corta; no meio, pancada no chão; longe, investe. Bater na parede
    // durante a investida o atordoa, e essa é a janela para atacar. Na segunda fase fica vermelho e mais rápido.
    // Só ataque machuca (design, seção 4): encostar nele fora da investida não tira vida.
    [RequireComponent(typeof(Rigidbody2D))]
    public class OniBrain : MonoBehaviour, IDamageable, IHealthView
    {
        enum State { Chase, SlashWindup, SlamWindup, Recover, ChargeWindup, Charging, Stunned, Dead }

        // A morte do Oni abre a Vitória; a vida alimenta a barra do HUD.
        public event Action Died;
        public int CurrentHealth => health.Current;
        public int MaxHealth => health.Max;
        // A marca da fase 2 na barra do HUD lê daqui: o asset é o dono do número, e um 0,5 no HUD divergiria dele.
        public float PhaseTwoThreshold => stats.phaseTwoThreshold;

        [SerializeField] OniStats stats;
        [SerializeField] SlashArc slash;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer body;
        // O corpo (e não o quadro inteiro da animação) recebe golpes e é o que machuca na investida.
        [SerializeField] PolygonCollider2D bodyHitbox;
        // Pés: o que bate na parede e para a investida.
        [SerializeField] Collider2D feet;
        [SerializeField] GroundMark warning;
        [SerializeField] ShockwaveRing shockwave;
        [Header("Fogo e fumaça (design, seção 6)")]
        // A pancada explode em chamas em volta dele.
        [SerializeField] Sprite[] explosionFrames;
        [SerializeField] float explosionScale = 2f;
        // Fumaça nos pés enquanto o corte é avisado, e poeira no arco quando ele cai.
        [SerializeField] Sprite[] smokeFrames;
        [SerializeField] Sprite[] dustFrames;
        [SerializeField] float fxFrameTime = 0.08f;
        // O desenho do corte cresce até o tamanho do arco que acerta: o SlashCurved tem ~0,9 de alcance.
        [SerializeField] float slashEffectScale = 2.4f;
        [SerializeField] Color phaseTwoTint = new Color(1f, 0.6f, 0.6f);
        [SerializeField] float flashInterval = 0.1f;
        [SerializeField] float phaseTwoBlinkDuration = 1f;

        Rigidbody2D rb;
        Transform target;
        Health health;
        BossPhaseTracker phases;
        // Opcional: sem ele o Oni luta igual, só sem flash, fumaça e som.
        HitFeedback feedback;
        ContactFilter2D playerFilter;
        ContactFilter2D wallFilter;
        readonly Collider2D[] contacts = new Collider2D[4];
        readonly RaycastHit2D[] wallHits = new RaycastHit2D[4];
        int wallLayer;
        int playerMask;

        State state;
        float stateEndsAt;
        Vector2 lockedDirection;
        float speedMultiplier = 1f;
        float phaseTwoBlinkEndsAt = float.NegativeInfinity;
        float nextFlashAt;
        float slamReadyAt;
        float vanishAt = float.PositiveInfinity;
        bool contactDone;
        FxSprite feetSmoke;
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
            playerMask = LayerMask.GetMask("Player");
            playerFilter = ContactFilter2D.noFilter;
            playerFilter.SetLayerMask(playerMask);
            playerFilter.useTriggers = true;
            wallFilter = ContactFilter2D.noFilter;
            wallFilter.SetLayerMask(1 << wallLayer);
            wallFilter.useTriggers = false;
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
                    else if (now >= slamReadyAt)
                        StartSlam(toTarget.normalized);
                    else
                        Play("walk");
                    break;

                case State.SlashWindup:
                    // Clarão: o primeiro quadro do ataque fica parado e pisca branco até o golpe (design, seção 6).
                    Flash(now);
                    if (now >= stateEndsAt)
                    {
                        animator.speed = 1f;
                        warning.Hide();
                        StopFeetSmoke();
                        slash.Swing(lockedDirection, new Strike
                        {
                            Reach = stats.slashRadius,
                            Angle = stats.slashAngle,
                            Damage = stats.damage,
                            Knockback = 1f,
                            Frames = slash.EffectFrames,
                            EffectScale = slashEffectScale,
                        }, false, 1f);
                        RaiseDust();
                        if (feedback != null)
                            feedback.Play(Sfx.Swing);
                        Enter(State.Recover, stats.slashRecover);
                    }
                    break;

                case State.SlamWindup:
                    if (now >= stateEndsAt)
                    {
                        warning.Hide();
                        shockwave.Launch(transform.position, stats.ringSpeed, stats.ringMaxRadius, stats.ringThickness, stats.damage, playerMask);
                        if (explosionFrames != null && explosionFrames.Length > 0)
                            FxSprite.Play(explosionFrames, fxFrameTime, transform.position, explosionScale);
                        if (feedback != null)
                            feedback.Play(Sfx.Hit);
                        slamReadyAt = now + stats.slamCooldown;
                        Enter(State.Recover, stats.slamRecover);
                    }
                    break;

                case State.ChargeWindup:
                    if (now >= stateEndsAt)
                    {
                        warning.Hide();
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

        public void TakeDamage(int amount, Vector2 direction, float knockback = 1f)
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
            // Mesmo centro, raio e ângulo que o SlashArc usa para acertar.
            warning.ShowSector(slash.transform.position, direction, stats.slashRadius, stats.slashAngle);
            if (smokeFrames != null && smokeFrames.Length > 0)
                feetSmoke = FxSprite.Play(smokeFrames, fxFrameTime, transform.position, 1f, loop: true);
        }

        void StartSlam(Vector2 direction)
        {
            lockedDirection = direction;
            Enter(State.SlamWindup, stats.slamWindup);
            // Os quadros de carga são a arma erguida; a marca é o anel no tamanho em que ele nasce.
            Play(Side("charge"));
            warning.ShowRing(transform.position, 0f, stats.ringThickness);
        }

        void StartCharge(Vector2 direction)
        {
            lockedDirection = direction;
            Enter(State.ChargeWindup, stats.chargeWarning);
            Play(Side("charge"));
            warning.ShowPolygon(ChargeSweep(direction, out float travel));
            // As setas correm pelo meio da faixa, que é a área varrida pelo corpo, e não pelos pés: saindo dos
            // pés, elas corriam na borda de baixo da faixa.
            warning.ShowArrows(bodyHitbox.bounds.center, direction, travel);
        }

        // A área que o corpo varre até os pés baterem na parede. O corpo é convexo, então essa área é
        // exatamente o envoltório convexo do corpo no começo e no fim do caminho.
        List<Vector2> ChargeSweep(Vector2 direction, out float travel)
        {
            int count = feet.Cast(direction, wallFilter, wallHits, 50f);
            travel = 50f;
            for (int i = 0; i < count; i++)
                travel = Mathf.Min(travel, wallHits[i].distance);

            var points = new List<Vector2>();
            Vector2 offset = direction * travel;
            foreach (var p in bodyHitbox.points)
            {
                Vector2 world = bodyHitbox.transform.TransformPoint(p + bodyHitbox.offset);
                points.Add(world);
                points.Add(world + offset);
            }
            return ConvexHull(points);
        }

        void TryContactDamage()
        {
            int count = bodyHitbox.Overlap(playerFilter, contacts);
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

        void Flash(float now)
        {
            if (feedback == null || now < nextFlashAt)
                return;
            feedback.Flash(body);
            nextFlashAt = now + flashInterval;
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
            warning.Hide();
            StopFeetSmoke();
            shockwave.Stop();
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

        // Desligado no meio de um aviso (a arena some no Game Over), a fumaça e o anel ficariam no ar sozinhos.
        void OnDisable()
        {
            StopFeetSmoke();
            if (shockwave != null)
                shockwave.Stop();
        }

        void StopFeetSmoke()
        {
            if (feetSmoke != null)
                feetSmoke.Stop();
            feetSmoke = null;
        }

        // Poeira ao longo do arco do corte, nas pontas e no meio, onde a lâmina passou.
        void RaiseDust()
        {
            if (dustFrames == null || dustFrames.Length == 0)
                return;
            float baseAngle = Mathf.Atan2(lockedDirection.y, lockedDirection.x) * Mathf.Rad2Deg;
            for (int i = -1; i <= 1; i++)
            {
                float a = (baseAngle + i * stats.slashAngle / 3f) * Mathf.Deg2Rad;
                var at = (Vector2)slash.transform.position + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * stats.slashRadius * 0.7f;
                FxSprite.Play(dustFrames, fxFrameTime, at);
            }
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

        // Envoltório convexo (cadeia monótona de Andrew); com 8 pontos, simples e sem alocação relevante.
        static List<Vector2> ConvexHull(List<Vector2> points)
        {
            points.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            var hull = new List<Vector2>();
            for (int pass = 0; pass < 2; pass++)
            {
                int start = hull.Count;
                for (int i = 0; i < points.Count; i++)
                {
                    var p = pass == 0 ? points[i] : points[points.Count - 1 - i];
                    while (hull.Count >= start + 2 && Cross(hull[hull.Count - 2], hull[hull.Count - 1], p) <= 0f)
                        hull.RemoveAt(hull.Count - 1);
                    hull.Add(p);
                }
                hull.RemoveAt(hull.Count - 1);
            }
            return hull;
        }

        static float Cross(Vector2 o, Vector2 a, Vector2 b) => (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
    }
}
