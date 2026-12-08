using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // Chefe (design, seção 6): perto, corta; no meio, pancada no chão; longe, investe. Bater na parede
    // durante a investida o atordoa, e essa é a janela para atacar. Na segunda fase, depois de uma virada em
    // que não leva golpe, fica vermelho, mais rápido e com avisos mais curtos; perto, o corte vira o combo de
    // cortes (corte, corte e investida) e, no meio, a pancada vira dupla. A distância continua escolhendo.
    // Só ataque machuca (design, seção 4): encostar nele fora da investida não tira vida.
    [RequireComponent(typeof(Rigidbody2D))]
    public class OniBrain : MonoBehaviour, IDamageable, IBoss
    {
        enum State { Chase, SlashWindup, SlamWindup, Recover, ChargeWindup, Charging, FanWindup, Stunned, Transition, Dead }

        // A morte do Oni solta as seis moedas; a vida alimenta a barra do HUD.
        public event Action Died;
        public int CurrentHealth => health.Current;
        public int MaxHealth => health.Max;
        // A marca da fase 2 na barra do HUD lê daqui: o asset é o dono do número, e um 0,5 no HUD divergiria dele.
        public float PhaseTwoThreshold => stats.phaseTwoThreshold;
        public string DisplayName => stats.displayName;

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
        // O segundo anel da pancada dupla: um anel por vez em cada componente.
        [SerializeField] ShockwaveRing secondShockwave;
        [Header("Virada da segunda fase (design, seção 6)")]
        [SerializeField] AudioClip roarSound;
        [SerializeField] float roarExplosionScale = 3f;
        [SerializeField] float roarShakeDuration = 0.6f;
        [SerializeField] float roarShakeStrength = 0.25f;
        // Luz 2D vermelha em volta dele, da virada até morrer: avermelha o chão perto e pulsa devagar. As chamas
        // nos pés que vinham antes cobriam os pés e pareciam um efeito preso nele (conferência do Lote 11).
        // Behaviour, e a intensidade por reflexão: a Light2D fica no módulo 2D do URP, que o Game.Runtime não
        // referencia (o mesmo caminho do CutscenePlayer).
        [SerializeField] Behaviour rageLight;
        [SerializeField] float rageLightIntensity = 1.2f;
        [SerializeField] float rageLightPulse = 0.4f;
        [SerializeField] float rageLightPeriod = 1.6f;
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
        // A bola de fogo do Ninja Adventure (FX/Projectile/Fireball), a mesma do atirador.
        [SerializeField] Sprite[] fireballFrames;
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
        float fanReadyAt;
        (float x, float y)[] fanDirections;
        float vanishAt = float.PositiveInfinity;
        // A morte toca a animação dela inteira antes da fumaça: com a fumaça na hora, ela cobriria a queda.
        float smokeAt = float.PositiveInfinity;
        // O corpo desenhado para a direita (LEIA.txt de Bosses); a esquerda é o espelho, com a área junto.
        Vector2[] rightBody;
        bool facingLeft;
        bool contactDone;
        FxSprite feetSmoke;
        System.Reflection.PropertyInfo rageLightIntensityProperty;
        PlayerController player;
        // Combo de cortes da segunda fase: 1 e 2 são os cortes; depois do 2º vem a investida.
        int comboStep;
        float secondRingAt = float.PositiveInfinity;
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
            this.player = player;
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
            rightBody = bodyHitbox.points;
        }

        // Um estado por vez, com o prazo em stateEndsAt e sem corrotina: a virada de fase e a morte cortam qualquer golpe
        // no meio só trocando o estado (EnterPhaseTwo, OnHealthDied). Em Chase a distância escolhe o golpe; todo golpe
        // passa por um aviso de tempo fixo, sai e cai em Recover, a janela em que o ninja bate sem ser atacado (a investida
        // que bate na parede cai em Stunned, uma janela maior). O segundo anel da pancada dupla fica fora do switch, para
        // sair no tempo dele mesmo que o estado já tenha mudado.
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

            UpdateTint(now);
            PulseRageLight(now);
            if (now >= secondRingAt)
            {
                secondRingAt = float.PositiveInfinity;
                LaunchRing(secondShockwave);
            }
            Vector2 toTarget = target.position - transform.position;

            switch (state)
            {
                case State.Chase:
                    float distance = toTarget.magnitude;
                    if (distance <= stats.slashRange)
                    {
                        comboStep = phases.Phase == 2 ? 1 : 0;
                        StartSlash(toTarget.normalized);
                    }
                    else if (distance >= stats.chargeMinDistance)
                    {
                        // Longe, na segunda fase, o leque sai no lugar da investida quando a recarga dele acabou.
                        if (phases.Phase == 2 && now >= fanReadyAt)
                            StartFan(toTarget.normalized);
                        else
                            StartCharge(toTarget.normalized);
                    }
                    else if (now >= slamReadyAt)
                        StartSlam(toTarget.normalized);
                    else
                    {
                        Face(toTarget.x);
                        Play("walk");
                    }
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
                        // No combo, o 2º corte mira de novo e o 3º passo é a investida, cada um com o próprio aviso.
                        Vector2 aim = ((Vector2)(target.position - transform.position)).normalized;
                        if (comboStep == 1)
                        {
                            comboStep = 2;
                            StartSlash(aim);
                        }
                        else if (comboStep == 2)
                        {
                            comboStep = 0;
                            StartCharge(aim);
                        }
                        else
                            Enter(State.Recover, stats.slashRecover);
                    }
                    break;

                case State.SlamWindup:
                    if (now >= stateEndsAt)
                    {
                        warning.Hide();
                        LaunchRing(shockwave);
                        slamReadyAt = now + stats.slamCooldown;
                        // Na segunda fase a pancada é dupla: ele fica parado até o segundo anel sair.
                        float extra = 0f;
                        if (phases.Phase == 2)
                        {
                            secondRingAt = now + stats.doubleSlamDelay;
                            extra = stats.doubleSlamDelay;
                        }
                        Enter(State.Recover, stats.slamRecover + extra);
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

                case State.FanWindup:
                    Flash(now);
                    if (now >= stateEndsAt)
                    {
                        warning.Hide();
                        Restart("sweep");
                        FireFan();
                        fanReadyAt = now + stats.fanCooldown;
                        Enter(State.Recover, stats.fanRecover);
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

                case State.Transition:
                    if (now >= stateEndsAt)
                    {
                        state = State.Chase;
                        SetRageLight(true);
                    }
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

        // Parede, pilar, água do Sanzu ou nuvem (todos na layer Wall) param a investida e abrem a janela de ataque.
        void OnCollisionEnter2D(Collision2D collision) => TryStun(collision, false);

        // A investida que começa encostada não tem primeiro contato, e sem isto ele deslizava pela parede. Aqui só a
        // parede à frente conta: a das costas o atordoaria assim que ele saísse dela.
        void OnCollisionStay2D(Collision2D collision) => TryStun(collision, true);

        void TryStun(Collision2D collision, bool onlyAhead)
        {
            if (state != State.Charging || collision.collider.gameObject.layer != wallLayer)
                return;
            if (onlyAhead && !WallAhead(collision))
                return;

            animator.speed = 1f;
            Enter(State.Stunned, stats.stunDuration);
            Restart("hurt");
        }

        // A normal do contato aponta da parede para o Oni: contra a corrida, a parede está à frente.
        bool WallAhead(Collision2D collision)
        {
            for (int i = 0; i < collision.contactCount; i++)
                if (Vector2.Dot(collision.GetContact(i).normal, lockedDirection) < -0.5f)
                    return true;
            return false;
        }

        public void TakeDamage(int amount, Vector2 direction, float knockback = 1f)
        {
            // Desligado no Awake, o Oni não tem Health; o arco do ninja ainda pode acertá-lo.
            // Na virada ele não leva golpe (design, seção 6).
            if (!enabled || state == State.Dead || state == State.Transition)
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
            Enter(State.SlashWindup, Warning(stats.slashWindup));
            Face(direction.x);
            Restart("sweep");
            animator.speed = 0f;
            nextFlashAt = Time.time;
            // Mesmo centro, raio e ângulo que o SlashArc usa para acertar.
            warning.ShowSector(slash.transform.position, direction, stats.slashRadius, stats.slashAngle, stateEndsAt - Time.time);
            if (smokeFrames != null && smokeFrames.Length > 0)
                feetSmoke = FxSprite.Play(smokeFrames, fxFrameTime, transform.position, 1f, loop: true);
        }

        void StartSlam(Vector2 direction)
        {
            lockedDirection = direction;
            Enter(State.SlamWindup, Warning(stats.slamWindup));
            // O aviso é a clava erguida: o anel de fogo é o próprio golpe, sem marca no chão.
            Face(direction.x);
            Restart("club_raise");
        }

        void StartCharge(Vector2 direction)
        {
            lockedDirection = direction;
            Enter(State.ChargeWindup, Warning(stats.chargeWarning));
            Face(direction.x);
            Restart("club_raise");
            var sweep = ChargeSweep(direction, out float travel);
            warning.ShowPolygon(sweep);
            // As setas correm pelo meio da faixa, que é a área varrida pelo corpo, e não pelos pés: saindo dos
            // pés, elas corriam na borda de baixo da faixa. Elas têm a largura da faixa.
            warning.ShowArrows(bodyHitbox.bounds.center, direction, travel, SweepWidth(sweep, direction));
        }

        // Leque de fogo (design, seção 6): a mira trava, ele brilha e marca as linhas, cada uma da largura do tiro e
        // até a parede, que é onde o tiro some.
        void StartFan(Vector2 direction)
        {
            lockedDirection = direction;
            Enter(State.FanWindup, stats.fanWindup);
            Face(direction.x);
            Restart("idle");
            nextFlashAt = Time.time;
            fanDirections = FanLines.Directions(direction.x, direction.y, stats.fanLines, stats.fanSpacing);
            Vector2 from = slash.transform.position;
            var lines = new List<IList<Vector2>>();
            foreach (var (x, y) in fanDirections)
            {
                var along = new Vector2(x, y);
                var hit = Physics2D.CircleCast(from, stats.fanRadius, along, 50f, 1 << wallLayer);
                Vector2 to = from + along * (hit.collider != null ? hit.distance : 50f);
                var side = new Vector2(-along.y, along.x) * stats.fanRadius;
                lines.Add(new[] { from + side, to + side, to - side, from - side });
            }
            warning.ShowPolygons(lines);
        }

        void FireFan()
        {
            var shot = new Projectile.Shot
            {
                Frames = fireballFrames,
                FrameTime = fxFrameTime,
                Speed = stats.fanSpeed,
                Damage = stats.fanDamage,
                Knockback = 1f,
                Targets = playerMask,
                Radius = stats.fanRadius,
            };
            foreach (var (x, y) in fanDirections)
                Projectile.Fire(shot, slash.transform.position, new Vector2(x, y));
            if (feedback != null)
                feedback.Play(Sfx.Swing);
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

        // A largura da faixa, de um lado ao outro, medida na perpendicular da corrida.
        static float SweepWidth(List<Vector2> sweep, Vector2 direction)
        {
            var side = new Vector2(-direction.y, direction.x);
            float min = float.MaxValue, max = float.MinValue;
            foreach (var p in sweep)
            {
                float d = Vector2.Dot(p, side);
                min = Mathf.Min(min, d);
                max = Mathf.Max(max, d);
            }
            return max - min;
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

        // A virada (design, seção 6): para o que estava fazendo, ruge, a tela treme e a explosão de chamas
        // empurra o ninja para longe, sem dano. Durante a transição ele não leva golpe.
        void EnterPhaseTwo()
        {
            speedMultiplier = stats.phaseTwoSpeedMultiplier;
            phaseTwoBlinkEndsAt = Time.time + phaseTwoBlinkDuration;
            warning.Hide();
            StopFeetSmoke();
            animator.speed = 1f;
            comboStep = 0;
            Enter(State.Transition, stats.phaseTwoTransition);
            Play("idle");
            if (feedback != null)
            {
                feedback.PlayClip(roarSound);
                feedback.Impact(0f, roarShakeDuration, roarShakeStrength);
            }
            if (explosionFrames != null && explosionFrames.Length > 0)
                FxSprite.Play(explosionFrames, fxFrameTime, transform.position, roarExplosionScale);
            Vector2 away = target.position - transform.position;
            player.Shove(away.sqrMagnitude > 0.0001f ? away : Vector2.left, stats.phaseTwoPush);
        }

        // Na segunda fase todo aviso dura menos (design, seção 5).
        float Warning(float duration) => phases.Phase == 2 ? duration * stats.phaseTwoWarningScale : duration;

        void LaunchRing(ShockwaveRing ring)
        {
            ring.Launch(transform.position, stats.ringSpeed, stats.ringMaxRadius, stats.ringThickness, stats.damage, playerMask);
            if (explosionFrames != null && explosionFrames.Length > 0)
                FxSprite.Play(explosionFrames, fxFrameTime, transform.position, explosionScale);
            if (feedback != null)
                feedback.Play(Sfx.Hit);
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
            SetRageLight(false);
            shockwave.Stop();
            if (secondShockwave != null)
                secondShockwave.Stop();
            secondRingAt = float.PositiveInfinity;
            slash.gameObject.SetActive(false);
            foreach (var hitbox in GetComponents<Collider2D>())
                hitbox.enabled = false;
            rb.linearVelocity = Vector2.zero;
            Restart("death");
            smokeAt = Time.time + ClipLength("Oni_death");
            if (feedback != null)
                feedback.Play(Sfx.Death);
            Died?.Invoke();
        }

        // Desligado no meio de um aviso (a arena some no Game Over), a fumaça e o anel ficariam no ar sozinhos.
        void OnEnable() => Bosses.Add(this);

        void OnDisable()
        {
            Bosses.Remove(this);
            StopFeetSmoke();
            SetRageLight(false);
            if (shockwave != null)
                shockwave.Stop();
            if (secondShockwave != null)
                secondShockwave.Stop();
            secondRingAt = float.PositiveInfinity;
        }

        void SetRageLight(bool on)
        {
            if (rageLight != null)
                rageLight.enabled = on;
        }

        // Seno lento em volta da intensidade base: com a luz parada, o vermelho no chão parecia uma mancha.
        void PulseRageLight(float now)
        {
            if (rageLight == null || !rageLight.enabled)
                return;
            if (rageLightIntensityProperty == null)
                rageLightIntensityProperty = rageLight.GetType().GetProperty("intensity");
            float wave = Mathf.Sin(now * 2f * Mathf.PI / rageLightPeriod);
            rageLightIntensityProperty.SetValue(rageLight, rageLightIntensity + rageLightPulse * wave, null);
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

        // Vira para o lado do golpe ou do ninja; no empate (x = 0) fica como está, para não tremer.
        void Face(float x)
        {
            if (x == 0f || (x < 0f) == facingLeft)
                return;
            facingLeft = x < 0f;
            body.flipX = facingLeft;
            var points = new Vector2[rightBody.Length];
            for (int i = 0; i < points.Length; i++)
                points[i] = new Vector2(facingLeft ? -rightBody[i].x : rightBody[i].x, rightBody[i].y);
            bodyHitbox.points = points;
        }

        // A duração vem do clipe, que é o dono do tempo por quadro (OwnArtImporter); 0 sem o clipe.
        float ClipLength(string clipName)
        {
            foreach (var clip in animator.runtimeAnimatorController.animationClips)
                if (clip.name == clipName)
                    return clip.length;
            return 0f;
        }

        // Todo começo de golpe recomeça a animação do quadro 0 (design, seção 6). O Play pula o estado que já
        // está tocando, e o corte segura o quadro com a velocidade zero: com o ninja ainda no alcance, o Oni
        // saía do Recover direto para outro corte, e a animação ficava parada num quadro qualquer.
        void Restart(string animState)
        {
            playingState = animState;
            animator.Play(animState, 0, 0f);
        }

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
