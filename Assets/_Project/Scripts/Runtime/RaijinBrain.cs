using System;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O Raijin (design, seção 6), o chefe do Mundo 2: pune mais que o Fujin pela pressão, com menos tempo para reagir, e
    // não pelo dano. Flutua a meia distância do ninja e ataca numa ordem fixa, raios marcados, anel de trovão e linha de
    // raios, porque cada um pede uma resposta diferente: sair do círculo, o dash e sair pelo lado. Os círculos são o
    // CircleStrike do explosivo, com a camada do ninja. Só golpe machuca. Desenhado de frente, sem espelho.
    [RequireComponent(typeof(Rigidbody2D))]
    public class RaijinBrain : MonoBehaviour, IDamageable, IBoss
    {
        enum State { Float, MarkedWarning, RingWindup, RingFiring, LineRunning, Recover, Transition, Dead }
        enum Attack { Marked, Ring, Line }

        // A recompensa e a saída esperam a morte.
        public event Action Died;
        public int CurrentHealth => health.Current;
        public int MaxHealth => health.Max;
        public string DisplayName => stats.displayName;
        public float PhaseTwoThreshold => stats.phaseTwoThreshold;

        [SerializeField] RaijinStats stats;
        [SerializeField] Animator animator;
        // No prefab ele ordena pelo pivô (os pés), como o santuário da arena: pelo centro, os quadros altos do slam (80 px)
        // subiam o ponto acima do pivô do santuário, e o Raijin sumia atrás da escada.
        [SerializeField] SpriteRenderer body;
        // Reaproveitados entre os raios marcados e a linha, que nunca estão no chão juntos.
        [SerializeField] CircleStrike[] strikes;
        // Um anel por componente: são 3 no ar ao mesmo tempo.
        [SerializeField] ShockwaveRing[] rings;

        static readonly Attack[] Order = { Attack.Marked, Attack.Ring, Attack.Line };

        // Cada círculo tem a hora de aparecer e a de cair: na linha eles aparecem um depois do outro.
        struct PendingStrike
        {
            public bool Waiting, Shown;
            public Vector2 At;
            public float ShowAt, StrikeAt, Warning;
        }

        Rigidbody2D rb;
        Transform target;
        Collider2D playerFeet;
        Health health;
        BossPhaseTracker phase;
        HitFeedback feedback;
        int playerMask;
        PendingStrike[] pending;
        float[] ringAt;

        State state;
        float stateEndsAt;
        int nextAttack;
        string playingState;
        float vanishAt = float.PositiveInfinity;
        float smokeAt = float.PositiveInfinity;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            var player = FindAnyObjectByType<PlayerController>();
            // Sem o asset ou sem o ninja, cada Update estouraria NullReferenceException: um erro só, e ele fica parado.
            if (stats == null || player == null)
            {
                Debug.LogError($"{name}: RaijinBrain sem {(stats == null ? "RaijinStats" : "ninja ativo na cena")}; componente desligado.", this);
                enabled = false;
                return;
            }

            target = player.transform;
            foreach (var c in player.GetComponentsInChildren<Collider2D>())
                if (!c.isTrigger)
                    playerFeet = c;
            feedback = FindAnyObjectByType<HitFeedback>();
            // Sem invulnerabilidade: cada golpe do combo do ninja conta, como no Oni.
            health = new Health(stats.maxHealth, 0f);
            health.Died += OnHealthDied;
            phase = new BossPhaseTracker(stats.maxHealth, stats.phaseTwoThreshold);
            phase.EnteredPhaseTwo += StartTransition;
            playerMask = LayerMask.GetMask("Player");
            pending = new PendingStrike[strikes.Length];
            ringAt = new float[rings.Length];
            for (int i = 0; i < ringAt.Length; i++)
                ringAt[i] = float.PositiveInfinity;
            // Soltos na sala: filhos dele, os círculos no chão andariam junto se o ninja o empurrasse.
            var room = GetComponentInParent<RoomController>();
            foreach (var strike in strikes)
                strike.transform.SetParent(room != null ? room.transform : null, true);
            Enter(State.Float, stats.betweenAttacks);
        }

        // Um estado por vez, com o prazo em stateEndsAt e sem corrotina: a virada de fase e a morte cortam qualquer golpe
        // no meio só trocando o estado. Os raios marcados e os anéis já lançados andam fora do switch: dentro dele,
        // parariam no ar quando o Raijin volta a flutuar. Flutuando, ele chama o próximo golpe da ordem fixa.
        void Update()
        {
            float now = Time.time;
            if (state == State.Dead)
            {
                if (now >= smokeAt)
                {
                    smokeAt = float.PositiveInfinity;
                    vanishAt = now;
                    if (feedback != null)
                        vanishAt += feedback.SpawnSmoke(transform.position);
                }
                if (now >= vanishAt)
                    gameObject.SetActive(false);
                return;
            }

            UpdateStrikes(now);
            UpdateRings(now);

            switch (state)
            {
                case State.Float:
                    Play(rb.linearVelocity.sqrMagnitude > 0.01f ? "float" : "idle");
                    if (now >= stateEndsAt)
                        StartNextAttack();
                    break;

                case State.MarkedWarning:
                    if (now >= stateEndsAt)
                        Enter(State.Recover, stats.markedRecover);
                    break;

                case State.RingWindup:
                    if (now >= stateEndsAt)
                    {
                        Restart("slam_release");
                        for (int i = 0; i < rings.Length && i < stats.ringCount; i++)
                            ringAt[i] = now + i * stats.ringInterval;
                        // Parado até o último anel sair, e depois o tempo de ele se afastar.
                        Enter(State.RingFiring, (Mathf.Min(rings.Length, stats.ringCount) - 1) * stats.ringInterval + stats.ringRecover);
                    }
                    break;

                case State.LineRunning:
                    if (now >= stateEndsAt)
                        Enter(State.Recover, stats.lineRecover);
                    break;

                case State.Transition:
                    if (now >= stateEndsAt)
                        Enter(State.Float, stats.betweenAttacks);
                    break;

                case State.RingFiring:
                case State.Recover:
                    // Os golpes não estão em laço: quando a animação acaba, ele volta ao parado.
                    if (playingState != "idle" && animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
                        Play("idle");
                    if (now >= stateEndsAt)
                        Enter(State.Float, stats.betweenAttacks);
                    break;
            }
        }

        void FixedUpdate()
        {
            rb.linearVelocity = state == State.Float ? FloatVelocity() : Vector2.zero;
        }

        Vector2 FloatVelocity()
        {
            Vector2 toTarget = target.position - transform.position;
            float distance = toTarget.magnitude;
            if (distance > stats.maxDistance)
                return toTarget / distance * stats.moveSpeed;
            if (distance < stats.minDistance && distance > 0.0001f)
                return -toTarget / distance * stats.moveSpeed;
            return Vector2.zero;
        }

        void StartNextAttack()
        {
            var attack = Order[nextAttack];
            nextAttack = (nextAttack + 1) % Order.Length;
            if (attack == Attack.Marked)
                StartMarked();
            else if (attack == Attack.Ring)
                StartRing();
            else
                StartLine();
        }

        // Raios marcados: toca os tambores; um círculo em cima do ninja e os outros em volta, que enchem juntos.
        void StartMarked()
        {
            Vector2 at = NinjaFeet();
            int count = Mathf.Min(strikes.Length, MarkedCount());
            float warning = Warning(stats.markedWarning);
            var points = StrikePattern.Marked(at.x, at.y, count, stats.markedDistance, UnityEngine.Random.Range(0f, 360f));
            for (int i = 0; i < points.Length; i++)
                Schedule(i, new Vector2(points[i].x, points[i].y), Time.time, warning);
            Restart("drums");
            Enter(State.MarkedWarning, warning);
        }

        // Anel de trovão: a batida forte (slam_03, as baquetas no alto) é o aviso; o anel é o próprio golpe, sem marca.
        void StartRing()
        {
            float windup = Warning(stats.ringWindup);
            Restart("slam_windup");
            // Na segunda fase a batida inteira acelera junto, para o slam_03 continuar no fim da preparação mais curta.
            animator.speed = stats.ringWindup / windup;
            Enter(State.RingWindup, windup);
        }

        // Linha de raios: aponta a baqueta; a fila corre do Raijin até onde o ninja estava, um círculo por vez.
        void StartLine()
        {
            Vector2 from = transform.position;
            Vector2 to = NinjaFeet();
            int count = Mathf.Min(strikes.Length, stats.lineCount);
            float warning = Warning(stats.lineWarning);
            var points = StrikePattern.Line(from.x, from.y, to.x, to.y, count);
            for (int i = 0; i < points.Length; i++)
                Schedule(i, new Vector2(points[i].x, points[i].y), Time.time + i * stats.lineInterval, warning);
            Restart("point");
            Enter(State.LineRunning, (count - 1) * stats.lineInterval + warning);
        }

        int MarkedCount() => stats.markedCount + (phase.Phase == 2 ? stats.phaseTwoExtraCircles : 0);

        float Warning(float duration) => phase.Phase == 2 ? duration * stats.phaseTwoWarningScale : duration;

        // Segunda fase (design, seção 6): o golpe em curso para, e o que ainda não caiu some, para o rugido não virar
        // armadilha; os anéis já no ar seguem, porque já estavam à vista.
        void StartTransition()
        {
            CancelPending();
            Restart("roar");
            Enter(State.Transition, stats.transitionDuration);
        }

        Vector2 NinjaFeet() => playerFeet != null ? (Vector2)playerFeet.bounds.center : (Vector2)target.position;

        void Schedule(int slot, Vector2 at, float showAt, float warning)
        {
            pending[slot] = new PendingStrike { Waiting = true, At = at, ShowAt = showAt, Warning = warning };
        }

        void UpdateStrikes(float now)
        {
            for (int i = 0; i < pending.Length; i++)
            {
                if (!pending[i].Waiting)
                    continue;
                if (!pending[i].Shown && now >= pending[i].ShowAt)
                {
                    strikes[i].Show(pending[i].At, stats.circleRadius, pending[i].Warning);
                    pending[i].Shown = true;
                    pending[i].StrikeAt = now + pending[i].Warning;
                }
                if (pending[i].Shown && now >= pending[i].StrikeAt)
                {
                    // O raio cai no centro do círculo: é o pivô do desenho (LEIA.txt de Bosses).
                    strikes[i].Strike(stats.damage);
                    pending[i].Waiting = false;
                    if (feedback != null)
                        feedback.Play(Sfx.Hit);
                }
            }
        }

        void UpdateRings(float now)
        {
            for (int i = 0; i < ringAt.Length; i++)
            {
                if (now < ringAt[i])
                    continue;
                ringAt[i] = float.PositiveInfinity;
                rings[i].Launch(transform.position, stats.ringSpeed, stats.ringMaxRadius, stats.ringThickness, stats.damage, playerMask);
                if (feedback != null)
                    feedback.Play(Sfx.Hit);
            }
        }

        // O que está no chão some: os círculos que ainda não caíram e os anéis que ainda não saíram.
        void CancelPending()
        {
            if (pending != null)
                for (int i = 0; i < pending.Length; i++)
                {
                    if (pending[i].Waiting && strikes[i] != null)
                        strikes[i].Hide();
                    pending[i].Waiting = false;
                }
            if (ringAt != null)
                for (int i = 0; i < ringAt.Length; i++)
                    ringAt[i] = float.PositiveInfinity;
        }

        public void TakeDamage(int amount, Vector2 direction, float knockback = 1f)
        {
            // Desligado no Awake, ele não tem Health; o arco do ninja ainda pode acertá-lo.
            // No rugido ele não leva golpe: sem o flash, o ninja vê que o golpe não entrou.
            if (!enabled || state == State.Dead || state == State.Transition)
                return;
            health.TakeDamage(amount, Time.time);
            if (state != State.Dead)
                phase.ReportHealth(health.Current);
            // Chefe não é empurrado: só o flash mostra que o golpe entrou.
            if (state != State.Dead && feedback != null)
                feedback.Flash(body);
        }

        void OnHealthDied()
        {
            state = State.Dead;
            CancelPending();
            StopRings();
            foreach (var hitbox in GetComponentsInChildren<Collider2D>())
                hitbox.enabled = false;
            rb.linearVelocity = Vector2.zero;
            Restart("death");
            smokeAt = Time.time + ClipLength("Raijin_death");
            if (feedback != null)
                feedback.Play(Sfx.Death);
            Died?.Invoke();
        }

        // Desligado no meio de um golpe (a arena some no Game Over), os círculos e os anéis ficariam sozinhos na sala.
        void OnEnable() => Bosses.Add(this);

        void OnDisable()
        {
            Bosses.Remove(this);
            CancelPending();
            StopRings();
        }

        void StopRings()
        {
            if (rings == null)
                return;
            foreach (var ring in rings)
                if (ring != null)
                    ring.Stop();
        }

        void Enter(State next, float duration)
        {
            state = next;
            stateEndsAt = Time.time + duration;
        }

        // A duração vem do clipe, que é o dono do tempo por quadro (OwnArtImporter); 0 sem o clipe.
        float ClipLength(string clipName)
        {
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
                if (clip.name == clipName)
                    return clip.length;
            return 0f;
        }

        // Todo golpe recomeça a animação do quadro 0 (design, seção 6); o Play pula o estado que já está tocando.
        void Restart(string animState)
        {
            animator.speed = 1f;
            playingState = animState;
            animator.Play(animState, 0, 0f);
        }

        void Play(string animState)
        {
            if (animState == playingState)
                return;
            animator.speed = 1f;
            playingState = animState;
            animator.Play(animState, 0, 0f);
        }
    }
}
