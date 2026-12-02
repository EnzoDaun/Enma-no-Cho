using System;
using System.Collections.Generic;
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
        // O aviso é o arco do golpe no chão, na cor dos avisos (design, seção 6).
        [SerializeField] GroundMark warning;
        // O golpe levanta fumaça no arco.
        [SerializeField] Sprite[] smokeFrames;
        [SerializeField] float smokeFrameTime = 0.08f;
        [SerializeField] float smokeScale = 0.75f;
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
        // Os pés: largura do círculo que testa a vista e ponto de onde ele sai.
        BoxCollider2D feet;
        RoomController room;
        List<Vector2> path = new List<Vector2>();
        int pathIndex;
        float repathAt;
        Vector2 chaseDirection;
        ContactFilter2D wallFilter;
        readonly RaycastHit2D[] sightHits = new RaycastHit2D[1];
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
            room = GetComponentInParent<RoomController>(true);
            wallFilter = ContactFilter2D.noFilter;
            wallFilter.SetLayerMask(LayerMask.GetMask("Wall"));
            wallFilter.useTriggers = false;
            foreach (var box in GetComponents<BoxCollider2D>())
                if (!box.isTrigger)
                    feet = box;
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
                bool deathOver = death.IsName(CharacterAnimation.State(CharacterAction.Death, facing)) && death.normalizedTime >= 1f;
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
                    chaseDirection = ChaseDirection(now);
                    if (toTarget.magnitude <= stats.attackRange)
                    {
                        // A direção trava aqui: o aviso mostra onde o golpe vai cair.
                        attackDirection = toTarget.normalized;
                        warning.ShowSector(slash.transform.position, attackDirection, stats.slashRadius, stats.slashAngle, stats.windupDuration);
                        Enter(State.Windup, stats.windupDuration);
                    }
                    break;

                case State.Windup:
                    if (now >= stateEndsAt)
                    {
                        // Attack dura um quadro: o golpe acerta na hora e o Recover segura a pose de ataque.
                        warning.Hide();
                        slash.Swing(attackDirection, stats.slashRadius, stats.slashAngle, stats.damage);
                        RaiseSmoke();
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
                rb.linearVelocity = state == State.Chase ? chaseDirection * stats.moveSpeed : Vector2.zero;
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
                warning.Hide();
                body.color = Color.white;
                slash.gameObject.SetActive(false);
                foreach (var hitbox in GetComponents<Collider2D>())
                    hitbox.enabled = false;
                rb.linearVelocity = Vector2.zero;
                knockbackEndsAt = float.NegativeInfinity;
                // Cai para o lado para onde olhava; o facing não muda mais depois daqui, e o fim da morte é conferido nele.
                Play(CharacterAnimation.State(CharacterAction.Death, facing));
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

        // Com o ninja à vista, reto até ele; sem vista, pelo caminho da grade da sala (design, seção 6). Indo
        // sempre reto, o monge parava empurrando o pilar da Sala 1 e a beira do lago da Sala 2.
        Vector2 ChaseDirection(float now)
        {
            Vector2 toTarget = target.position - transform.position;
            if (room == null || CanSee(toTarget))
            {
                path.Clear();
                return toTarget.normalized;
            }
            if (now >= repathAt)
            {
                path = room.Path(transform.position, target.position);
                // O primeiro ponto é a célula onde o monge já está.
                pathIndex = path.Count > 1 ? 1 : 0;
                repathAt = now + stats.repathInterval;
            }
            while (pathIndex < path.Count - 1 && Vector2.Distance(transform.position, path[pathIndex]) < 0.1f)
                pathIndex++;
            // Sem caminho (ninja cercado), espera em vez de empurrar a parede.
            if (path.Count == 0)
                return Vector2.zero;
            return (path[pathIndex] - (Vector2)transform.position).normalized;
        }

        // Um círculo da largura dos pés, lançado até o ninja, que não bate em nada da sala (design, seção 5):
        // uma linha fina passaria rente ao pilar onde o corpo do monge não passa.
        bool CanSee(Vector2 toTarget)
        {
            if (feet == null)
                return true;
            Vector2 origin = (Vector2)transform.position + feet.offset;
            float radius = feet.size.x / 2f;
            return Physics2D.CircleCast(origin, radius, toTarget.normalized, wallFilter, sightHits, toTarget.magnitude) == 0;
        }

        // Três nuvens no arco, nas pontas e no meio, a dois terços do alcance: a poeira mostra onde o golpe pegou.
        void RaiseSmoke()
        {
            if (smokeFrames == null || smokeFrames.Length == 0)
                return;
            float baseAngle = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg;
            for (int i = -1; i <= 1; i++)
            {
                float a = (baseAngle + i * stats.slashAngle / 3f) * Mathf.Deg2Rad;
                var at = (Vector2)slash.transform.position + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * stats.slashRadius * 0.66f;
                FxSprite.Play(smokeFrames, smokeFrameTime, at, smokeScale);
            }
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
