using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.Runtime
{
    // O que todo inimigo comum faz (design, seção 6): a navegação pela grade da sala, o empurrão dos golpes, a vida
    // com a barrinha, o HitFeedback, a morte em fumaça e as moedas. Cada cérebro só decide o que faz a cada quadro.
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class EnemyBrain : MonoBehaviour, IDamageable, IHealthView
    {
        // Sem este evento a sala não sabe que o inimigo morreu e a porta nunca abre.
        public event Action Died;
        public int CurrentHealth => health.Current;
        public int MaxHealth => health.Max;

        [SerializeField] protected EnemyStats stats;
        [SerializeField] protected Animator animator;
        [SerializeField] protected SpriteRenderer body;
        [SerializeField] protected Color windupTint = Color.red;
        [SerializeField] protected float blinkInterval = 0.1f;
        [SerializeField] Coin coinPrefab;
        // As moedas se espalham um pouco em volta do corpo, para se ver quantas caíram.
        [SerializeField] float coinSpread = 0.3f;

        protected Rigidbody2D rb;
        protected Transform target;
        protected Health health;
        // Opcional: sem ele o inimigo luta igual, só sem flash, fumaça e som.
        protected HitFeedback feedback;
        protected Direction facing = Direction.Down;
        protected bool Dead { get; private set; }

        // Os pés: largura do círculo que testa a vista e ponto de onde ele sai.
        BoxCollider2D feet;
        RoomController room;
        List<Vector2> path = new List<Vector2>();
        int pathIndex;
        float repathAt;
        ContactFilter2D wallFilter;
        readonly RaycastHit2D[] sightHits = new RaycastHit2D[1];
        readonly RaycastHit2D[] castHits = new RaycastHit2D[4];
        Vector2 knockback;
        float knockbackEndsAt = float.NegativeInfinity;
        float vanishAt = float.PositiveInfinity;
        string playingState;

        // O monge cai com a pose de morte; os outros papéis não têm essa animação e somem na fumaça (design, seção 6).
        protected virtual bool HasDeathAnimation => false;

        // A velocidade que o cérebro quer neste passo da física; o empurrão de um golpe passa por cima.
        protected abstract Vector2 DesiredVelocity { get; }

        protected abstract void Think(float now, Vector2 toTarget);

        // Chamados por TakeDamage: o golpe que não matou, e a morte, antes da fumaça.
        protected virtual void OnHurt() { }
        protected virtual void OnDeath() { }

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            var player = FindAnyObjectByType<PlayerController>();

            // Sem o asset ou sem o ninja, cada Update estouraria NullReferenceException: um erro só, e o inimigo fica parado.
            if (stats == null || player == null)
            {
                Debug.LogError($"{name}: {GetType().Name} sem {(stats == null ? "EnemyStats" : "ninja ativo na cena")}; componente desligado.", this);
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
            if (Dead)
            {
                // Com fumaça, some quando ela acaba; sem HitFeedback, quando o quadro de morte termina.
                if (now >= vanishAt || (feedback == null && DeathAnimationOver()))
                    gameObject.SetActive(false);
                return;
            }
            Think(now, target.position - transform.position);
        }

        void FixedUpdate()
        {
            // O empurrão vence qualquer estado: é o que faz o golpe do ninja pesar (design, seção 4).
            if (Time.time < knockbackEndsAt)
                rb.linearVelocity = knockback;
            else
                rb.linearVelocity = Dead ? Vector2.zero : DesiredVelocity;
        }

        public void TakeDamage(int amount, Vector2 direction, float knockbackScale = 1f)
        {
            // Desligado no Awake, o inimigo não tem Health; o arco do ninja ainda pode acertá-lo.
            if (!enabled || Dead)
                return;

            health.TakeDamage(amount, Time.time);
            if (health.IsDead)
            {
                Die();
                return;
            }

            Push(direction, knockbackScale);
            if (feedback != null)
                feedback.Flash(body);
            OnHurt();
        }

        // O empurrão do golpe, sem o dano: o Fūton usa este (design, seção 4). O tanque tem o empurrão zerado no asset:
        // leva o dano, mas não sai do lugar (design, seção 6).
        public void Push(Vector2 direction, float knockbackScale = 1f)
        {
            if (!enabled || Dead)
                return;
            knockback = direction.normalized * stats.knockbackSpeed * knockbackScale;
            knockbackEndsAt = Time.time + stats.knockbackDuration;
        }

        void Die()
        {
            Dead = true;
            OnDeath();
            body.color = Color.white;
            foreach (var hitbox in GetComponents<Collider2D>())
                hitbox.enabled = false;
            rb.linearVelocity = Vector2.zero;
            knockbackEndsAt = float.NegativeInfinity;
            // Cai para o lado para onde olhava; o facing não muda mais depois daqui, e o fim da morte é conferido nele.
            if (HasDeathAnimation)
                Play(CharacterAnimation.State(CharacterAction.Death, facing));
            else
                body.enabled = false;
            DropCoins();
            if (feedback != null)
            {
                feedback.Play(Sfx.Death);
                vanishAt = Time.time + feedback.SpawnSmoke(transform.position);
            }
        }

        bool DeathAnimationOver()
        {
            if (!HasDeathAnimation)
                return true;
            var death = animator.GetCurrentAnimatorStateInfo(0);
            return death.IsName(CharacterAnimation.State(CharacterAction.Death, facing)) && death.normalizedTime >= 1f;
        }

        // Filhas da sala: somem com ela, como o inimigo.
        void DropCoins()
        {
            if (coinPrefab == null)
                return;
            for (int i = 0; i < stats.coins; i++)
                Instantiate(coinPrefab, (Vector2)transform.position + UnityEngine.Random.insideUnitCircle * coinSpread, Quaternion.identity, transform.parent);
        }

        // Com o ninja à vista, reto até ele; sem vista, pelo caminho da grade da sala (design, seção 6). Indo
        // sempre reto, o inimigo parava empurrando o pilar da Sala 1 e a beira do lago da Sala 2.
        protected Vector2 ChaseDirection(float now)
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
                // O primeiro ponto é a célula onde o inimigo já está.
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
        // uma linha fina passaria rente ao pilar onde o corpo do inimigo não passa.
        protected bool CanSee(Vector2 toTarget)
        {
            if (feet == null)
                return true;
            Vector2 origin = (Vector2)transform.position + feet.offset;
            float radius = feet.size.x / 2f;
            return Physics2D.CircleCast(origin, radius, toTarget.normalized, wallFilter, sightHits, toTarget.magnitude) == 0;
        }

        // Andando nesta direção, os pés bateriam numa parede de frente antes desta distância? É o que trava o recuo do atirador.
        // Lança o próprio colisor dos pés, como o corpo andaria. Só conta a parede com a face contra a direção: a parede
        // ao lado, em que ele raspa, deixa deslizar, e contada travaria o recuo de quem ainda tem para onde ir.
        protected bool BlockedToward(Vector2 direction, float distance)
        {
            if (feet == null)
                return false;
            var dir = direction.normalized;
            int count = feet.Cast(dir, wallFilter, castHits, distance, true);
            for (int i = 0; i < count; i++)
                if (Vector2.Dot(castHits[i].normal, dir) < -0.5f)
                    return true;
            return false;
        }

        protected void Play(string animState)
        {
            if (animState == playingState)
                return;

            playingState = animState;
            animator.Play(animState, 0, 0f);
        }
    }
}
