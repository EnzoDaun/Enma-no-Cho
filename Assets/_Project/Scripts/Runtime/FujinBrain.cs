using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O Fujin (design, seção 6), o primeiro chefe: ensina a sair da área marcada e a usar o dash, que o Oni cobra no fim.
    // Flutua a meia distância do ninja e ataca numa ordem fixa: redemoinhos, rajada, lâminas e rajada, porque o desafio é
    // a rajada empurrar o ninja para os redemoinhos. Sem segunda fase. Só golpe machuca: encostar nele não tira vida.
    // Desenhado de frente, sem espelho (arte própria, LEIA.txt de Bosses).
    [RequireComponent(typeof(Rigidbody2D))]
    public class FujinBrain : MonoBehaviour, IDamageable, IBoss
    {
        enum State { Float, GustWarning, Gusting, WhirlwindCast, BladeWindup, Recover, Dead }
        enum Attack { Whirlwinds, Gust, Blades }

        // A recompensa e a saída esperam a morte.
        public event Action Died;
        public int CurrentHealth => health.Current;
        public int MaxHealth => health.Max;
        public string DisplayName => stats.displayName;
        // Sem segunda fase (design, seção 6): a barra não mostra a marca.
        public float PhaseTwoThreshold => 0f;

        [SerializeField] FujinStats stats;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer body;
        // Os pés: o que a parede segura enquanto ele flutua, e de onde a faixa da rajada sai.
        [SerializeField] Collider2D feet;
        [SerializeField] GroundMark warning;
        // Reaproveitados: no máximo 3 de uma vez (FujinStats), e só chama de novo quando todos sumiram.
        [SerializeField] Whirlwind[] whirlwinds;
        // De onde as lâminas saem e as linhas do leque começam: a boca do saco, na altura do corpo.
        [SerializeField] Transform muzzle;
        [SerializeField] Sprite[] bladeFrames;
        [SerializeField] Sprite[] bladeSlashFrames;
        [SerializeField] float fxFrameTime = 0.08f;
        [SerializeField] float flashInterval = 0.1f;
        [Header("Volta da rajada ao parado (LEIA.txt de Bosses)")]
        // O gust_release tem 8 quadros: 04 a 08, depois 02, 01 e 00. O gust_08 (o 5º) fica segurado enquanto o vento sopra;
        // tocado direto, o saco voltava sobre a cabeça no meio da rajada.
        [SerializeField] int gustReleaseFrames = 8;
        [SerializeField] int gustHoldFrame = 4;

        static readonly Attack[] Order = { Attack.Whirlwinds, Attack.Gust, Attack.Blades, Attack.Gust };

        Rigidbody2D rb;
        Transform target;
        PlayerController player;
        Collider2D playerFeet;
        // O corpo do ninja (o gatilho que leva golpe): é para ele que as lâminas miram.
        Collider2D playerBody;
        Health health;
        HitFeedback feedback;
        Transform room;
        int wallMask;
        int playerMask;

        State state;
        float stateEndsAt;
        int nextAttack;
        float nextFlashAt;
        string playingState;
        float vanishAt = float.PositiveInfinity;
        float smokeAt = float.PositiveInfinity;

        WindBand gust;
        Vector2 gustOrigin, gustDirection;
        float gustHoldAt;
        bool gustHeld;
        (float x, float y)[] bladeDirections;
        Vector2 bladeAim;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            player = FindAnyObjectByType<PlayerController>();
            // Sem o asset ou sem o ninja, cada Update estouraria NullReferenceException: um erro só, e ele fica parado.
            if (stats == null || player == null)
            {
                Debug.LogError($"{name}: FujinBrain sem {(stats == null ? "FujinStats" : "ninja ativo na cena")}; componente desligado.", this);
                enabled = false;
                return;
            }

            target = player.transform;
            // Os pés do ninja (o collider sólido): é o que a parede segura, e é por eles que o vento pega ou não.
            foreach (var c in player.GetComponentsInChildren<Collider2D>())
            {
                if (!c.isTrigger)
                    playerFeet = c;
                else
                    playerBody = c;
            }
            feedback = FindAnyObjectByType<HitFeedback>();
            // Sem invulnerabilidade: cada golpe do combo do ninja conta, como no Oni.
            health = new Health(stats.maxHealth, 0f);
            health.Died += OnHealthDied;
            var roomController = GetComponentInParent<RoomController>();
            room = roomController != null ? roomController.transform : null;
            wallMask = LayerMask.GetMask("Wall");
            playerMask = LayerMask.GetMask("Player");
            Enter(State.Float, stats.betweenAttacks);
        }

        // Um estado por vez, com o prazo em stateEndsAt e sem corrotina: a morte corta qualquer golpe no meio só trocando
        // o estado. Flutuando, ele espera o intervalo e chama o próximo golpe da ordem fixa (StartNextAttack); cada golpe
        // tem o aviso, a execução e o Recover, em que ele não ataca. Morto, espera a animação, solta a fumaça e some.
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

            switch (state)
            {
                case State.Float:
                    Play(rb.linearVelocity.sqrMagnitude > 0.01f ? "float" : "idle");
                    if (now >= stateEndsAt)
                        StartNextAttack();
                    break;

                case State.GustWarning:
                    if (now >= stateEndsAt)
                    {
                        warning.Hide();
                        Restart("gust_release");
                        gustHoldAt = now + (gustHoldFrame + 0.5f) * ClipLength("Fujin_gust_release") / gustReleaseFrames;
                        gustHeld = false;
                        Enter(State.Gusting, stats.gustDuration);
                        if (feedback != null)
                            feedback.Play(Sfx.Swing);
                    }
                    break;

                case State.Gusting:
                    if (!gustHeld && now >= gustHoldAt)
                    {
                        // Parado no meio do quadro, e não na borda, para o arredondamento não mostrar o vizinho.
                        animator.Play("gust_release", 0, (gustHoldFrame + 0.5f) / gustReleaseFrames);
                        animator.speed = 0f;
                        gustHeld = true;
                    }
                    if (now >= stateEndsAt)
                    {
                        // A soltura segue pelos gust_02, 01 e 00, e o Recover passa ao parado quando ela acaba.
                        animator.speed = 1f;
                        Enter(State.Recover, stats.gustRecover);
                    }
                    break;

                case State.WhirlwindCast:
                    if (now >= stateEndsAt)
                        Enter(State.Recover, stats.whirlwindRecover);
                    break;

                case State.BladeWindup:
                    Flash(now);
                    if (now >= stateEndsAt)
                    {
                        warning.Hide();
                        Restart("blade_cast");
                        FireBlades();
                        Enter(State.Recover, stats.bladeRecover);
                    }
                    break;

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
            if (state == State.Float)
                rb.linearVelocity = FloatVelocity();
            else
                rb.linearVelocity = Vector2.zero;

            if (state == State.Gusting)
                Blow();
        }

        // Fica entre a distância mínima e a máxima do ninja: perto, as lâminas não abrem; longe, a rajada não chega.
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
            // Enquanto houver redemoinho no ar, as lâminas tomam o lugar de chamar outros.
            if (attack == Attack.Whirlwinds && AnyWhirlwind())
                attack = Attack.Blades;

            Vector2 toTarget = target.position - transform.position;
            Vector2 aim = toTarget.sqrMagnitude > 0.0001f ? toTarget.normalized : Vector2.down;
            if (attack == Attack.Gust)
                StartGust(aim);
            else if (attack == Attack.Whirlwinds)
                StartWhirlwinds();
            else
                StartBlades(BladeAim(aim));
        }

        // Da boca do saco até o corpo do ninja: mirando dos pés aos pés, as linhas saíam da boca paralelas a essa mira e
        // passavam por cima do corpo dele, que tem 1,5 de altura.
        Vector2 BladeAim(Vector2 fallback)
        {
            if (playerBody == null)
                return fallback;
            Vector2 toBody = (Vector2)playerBody.bounds.center - (Vector2)muzzle.position;
            return toBody.sqrMagnitude > 0.0001f ? toBody.normalized : fallback;
        }

        // Rajada (design, seção 6): abre o saco (gust_03, o aviso) e marca a faixa até a parede ou a nuvem, com as setas
        // da investida do Oni no sentido do vento. O adereço não corta a faixa: o vento passa em volta dele, e quem se
        // protege é o ninja atrás do pilar (Blow).
        void StartGust(Vector2 direction)
        {
            gustOrigin = transform.position;
            gustDirection = direction;
            float length = WallDistance(gustOrigin, direction);
            gust = new WindBand(gustOrigin.x, gustOrigin.y, direction.x, direction.y, length, stats.gustWidth);
            var corners = new List<Vector2>();
            foreach (var (x, y) in gust.Corners())
                corners.Add(new Vector2(x, y));
            warning.ShowPolygon(corners);
            warning.ShowArrows(gustOrigin, direction, length, stats.gustWidth);
            Restart("gust_windup");
            Enter(State.GustWarning, stats.gustWarning);
        }

        // O vento soma ao movimento do ninja (PlayerController.Wind), e a parede e o pilar seguram o corpo dele pela
        // física. Atrás do pilar, a física sozinha não basta: o empurrão afastaria o ninja dele. Por isso o vento só pega
        // quem não tem adereço entre si e o começo da faixa, contra o vento, na largura dos pés.
        void Blow()
        {
            if (playerFeet == null)
                return;
            Vector2 at = playerFeet.bounds.center;
            if (!gust.Contains(at.x, at.y) || Sheltered(at))
                return;
            player.Wind(gustDirection * stats.windSpeed);
        }

        bool Sheltered(Vector2 at)
        {
            float back = Vector2.Dot(at - gustOrigin, gustDirection);
            float footRadius = Mathf.Min(playerFeet.bounds.extents.x, playerFeet.bounds.extents.y);
            foreach (var hit in Physics2D.CircleCastAll(at, footRadius, -gustDirection, back, wallMask))
                if (IsProp(hit.collider))
                    return true;
            return false;
        }

        // Até a primeira parede ou nuvem; o adereço não para a faixa.
        float WallDistance(Vector2 from, Vector2 direction)
        {
            const float far = 50f;
            float nearest = far;
            foreach (var hit in Physics2D.RaycastAll(from, direction, far, wallMask))
                if (!IsProp(hit.collider))
                    nearest = Mathf.Min(nearest, hit.distance);
            return nearest;
        }

        // Os adereços da sala ficam embaixo de Props (RoomBuilder; o RoomController.PropTiles lê o mesmo).
        static bool IsProp(Collider2D collider)
        {
            for (var t = collider.transform; t != null; t = t.parent)
                if (t.name == "Props")
                    return true;
            return false;
        }

        // Redemoinhos (design, seção 6): um círculo no chão onde cada um vai surgir, no chão livre e longe do ninja.
        void StartWhirlwinds()
        {
            int count = Mathf.Min(whirlwinds.Length, UnityEngine.Random.Range(stats.whirlwindMin, stats.whirlwindMax + 1));
            var placed = new List<Vector2>();
            for (int i = 0; i < count; i++)
            {
                if (!TryPickSpawn(placed, out Vector2 at))
                    break;
                placed.Add(at);
                Vector2 heading = UnityEngine.Random.insideUnitCircle;
                whirlwinds[i].Summon(at, heading, stats.whirlwindWarning, stats.whirlwindRadius, stats.whirlwindSpeed,
                    stats.whirlwindLifetime, stats.whirlwindDamage, playerMask);
                // Solto da sala, e não do Fujin: filho dele, o redemoinho andaria junto quando ele flutua.
                whirlwinds[i].transform.SetParent(room, true);
            }
            Restart("whirlwind_cast");
            Enter(State.WhirlwindCast, stats.whirlwindWarning);
        }

        // Sorteia na sala (20x11 tiles em volta do centro dela) até achar chão livre: sem parede, nuvem ou adereço embaixo
        // do círculo, longe do ninja, do Fujin e dos outros redemoinhos.
        bool TryPickSpawn(List<Vector2> placed, out Vector2 at)
        {
            Vector2 center = room != null ? (Vector2)room.position : (Vector2)transform.position;
            float clearance = stats.whirlwindRadius + 0.1f;
            for (int attempt = 0; attempt < 40; attempt++)
            {
                at = center + new Vector2(
                    UnityEngine.Random.Range(-RoomLayout.Width / 2f + 1f, RoomLayout.Width / 2f - 1f),
                    UnityEngine.Random.Range(-RoomLayout.Height / 2f + 1f, RoomLayout.Height / 2f - 1f));
                if (Vector2.Distance(at, target.position) < stats.whirlwindMinDistance)
                    continue;
                if (Vector2.Distance(at, transform.position) < 1.5f)
                    continue;
                if (Physics2D.OverlapCircle(at, clearance, wallMask) != null)
                    continue;
                bool crowded = false;
                foreach (var other in placed)
                    crowded |= Vector2.Distance(at, other) < stats.whirlwindRadius * 4f;
                if (!crowded)
                    return true;
            }
            at = Vector2.zero;
            return false;
        }

        bool AnyWhirlwind()
        {
            foreach (var w in whirlwinds)
                if (w != null && w.Active)
                    return true;
            return false;
        }

        // Lâminas de vento: o mesmo aviso do leque de fogo do Oni: a mira trava, ele pisca e marca as linhas,
        // cada uma da largura do tiro e até a parede, onde o tiro some.
        void StartBlades(Vector2 direction)
        {
            bladeAim = direction;
            bladeDirections = FanLines.Directions(direction.x, direction.y, stats.bladeLines, stats.bladeSpacing);
            Vector2 from = muzzle.position;
            var lines = new List<IList<Vector2>>();
            foreach (var (x, y) in bladeDirections)
            {
                var along = new Vector2(x, y);
                var hit = Physics2D.CircleCast(from, stats.bladeRadius, along, 50f, wallMask);
                Vector2 to = from + along * (hit.collider != null ? hit.distance : 50f);
                var side = new Vector2(-along.y, along.x) * stats.bladeRadius;
                lines.Add(new[] { from + side, to + side, to - side, from - side });
            }
            warning.ShowPolygons(lines);
            Restart("idle");
            nextFlashAt = Time.time;
            Enter(State.BladeWindup, stats.bladeWindup);
        }

        void FireBlades()
        {
            var shot = new Projectile.Shot
            {
                Frames = bladeFrames,
                FrameTime = fxFrameTime,
                Speed = stats.bladeSpeed,
                Damage = stats.bladeDamage,
                Knockback = 1f,
                Targets = playerMask,
                Radius = stats.bladeRadius,
            };
            foreach (var (x, y) in bladeDirections)
                Projectile.Fire(shot, muzzle.position, new Vector2(x, y));
            if (bladeSlashFrames != null && bladeSlashFrames.Length > 0)
                FxSprite.Play(bladeSlashFrames, fxFrameTime, muzzle.position, 1f, angle: Mathf.Atan2(bladeAim.y, bladeAim.x) * Mathf.Rad2Deg);
            if (feedback != null)
                feedback.Play(Sfx.Swing);
        }

        public void TakeDamage(int amount, Vector2 direction, float knockback = 1f)
        {
            // Desligado no Awake, ele não tem Health; o arco do ninja ainda pode acertá-lo.
            if (!enabled || state == State.Dead)
                return;
            health.TakeDamage(amount, Time.time);
            // Chefe não é empurrado: só o flash mostra que o golpe entrou.
            if (state != State.Dead && feedback != null)
                feedback.Flash(body);
        }

        void OnHealthDied()
        {
            state = State.Dead;
            animator.speed = 1f;
            warning.Hide();
            StopWhirlwinds();
            foreach (var hitbox in GetComponentsInChildren<Collider2D>())
                hitbox.enabled = false;
            rb.linearVelocity = Vector2.zero;
            Restart("death");
            smokeAt = Time.time + ClipLength("Fujin_death");
            if (feedback != null)
                feedback.Play(Sfx.Death);
            Died?.Invoke();
        }

        // Desligado no meio de um golpe (a arena some no Game Over), os redemoinhos ficariam soltos na sala.
        void OnEnable() => Bosses.Add(this);

        void OnDisable()
        {
            Bosses.Remove(this);
            StopWhirlwinds();
        }

        void StopWhirlwinds()
        {
            if (whirlwinds == null)
                return;
            foreach (var w in whirlwinds)
                if (w != null)
                    w.Stop();
        }

        void Flash(float now)
        {
            if (feedback == null || now < nextFlashAt)
                return;
            feedback.Flash(body);
            nextFlashAt = now + flashInterval;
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
            playingState = animState;
            animator.speed = 1f;
            animator.Play(animState, 0, 0f);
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
