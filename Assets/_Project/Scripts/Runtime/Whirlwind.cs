using UnityEngine;

namespace Game.Runtime
{
    // O redemoinho do Fujin (design, seção 6): o círculo no chão onde ele vai surgir enche pelo tempo do aviso; depois o
    // funil anda devagar numa direção, ricocheteia em tudo o que está na layer Wall (parede, nuvem e pilar) e some no
    // fim da vida. Encostar tira vida; o ninja não leva dois golpes seguidos pela invulnerabilidade dele, e o dash
    // atravessa pelo TakeDamage dele. O círculo é o pé do funil: o mesmo que bate na parede e que machuca.
    [RequireComponent(typeof(GroundMark))]
    public class Whirlwind : MonoBehaviour
    {
        // Filho, porque o GroundMark já ocupa o renderer deste objeto.
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] Sprite[] frames;
        // O tempo por quadro da arte do redemoinho: 100 ms.
        [SerializeField] float frameTime = 0.1f;

        enum State { Off, Warning, Moving }

        readonly Collider2D[] hits = new Collider2D[4];
        GroundMark mark;
        ContactFilter2D targetFilter;
        int wallMask;
        State state;
        float stateEndsAt, startedAt;
        float radius, speed, lifetime;
        int damage;
        Vector2 direction;

        public bool Active => state != State.Off;

        public void Summon(Vector2 at, Vector2 heading, float warning, float circleRadius, float moveSpeed, float life, int hitDamage, LayerMask targets)
        {
            gameObject.SetActive(true);
            if (mark == null)
                mark = GetComponent<GroundMark>();
            wallMask = LayerMask.GetMask("Wall");
            targetFilter = ContactFilter2D.noFilter;
            targetFilter.SetLayerMask(targets);
            targetFilter.useTriggers = true;
            transform.position = at;
            direction = heading.sqrMagnitude > 0.0001f ? heading.normalized : Vector2.right;
            radius = circleRadius;
            speed = moveSpeed;
            lifetime = life;
            damage = hitDamage;
            sprite.enabled = false;
            mark.ShowCircle(at, radius, warning);
            state = State.Warning;
            stateEndsAt = Time.time + warning;
        }

        public void Stop()
        {
            state = State.Off;
            if (mark != null)
                mark.Hide();
            gameObject.SetActive(false);
        }

        void Update()
        {
            float now = Time.time;
            if (state == State.Warning)
            {
                if (now < stateEndsAt)
                    return;
                mark.Hide();
                sprite.enabled = true;
                startedAt = now;
                state = State.Moving;
                stateEndsAt = now + lifetime;
            }
            if (state != State.Moving)
                return;
            if (now >= stateEndsAt)
            {
                Stop();
                return;
            }

            sprite.sprite = frames[Mathf.FloorToInt((now - startedAt) / frameTime) % frames.Length];
            Move(speed * Time.deltaTime);
            Touch();
        }

        // Anda o passo até encostar na parede e volta refletido; duas tentativas bastam para uma quina.
        void Move(float distance)
        {
            for (int attempt = 0; attempt < 2 && distance > 0f; attempt++)
            {
                var hit = Physics2D.CircleCast(transform.position, radius, direction, distance, wallMask);
                if (hit.collider == null)
                {
                    transform.position += (Vector3)(direction * distance);
                    return;
                }
                // Começando encostado (distância 0), a normal ainda aponta para fora da parede: refletir já solta.
                transform.position = hit.centroid + hit.normal * 0.01f;
                direction = Vector2.Reflect(direction, hit.normal).normalized;
                distance -= hit.distance;
            }
        }

        void Touch()
        {
            int count = Physics2D.OverlapCircle(transform.position, radius, targetFilter, hits);
            for (int i = 0; i < count; i++)
            {
                var victim = hits[i].GetComponentInParent<IDamageable>();
                if (victim == null)
                    continue;
                // Os dois colliders do ninja são um alvo só: um golpe por quadro; a invulnerabilidade dele cuida do resto.
                victim.TakeDamage(damage, (Vector2)hits[i].bounds.center - (Vector2)transform.position);
                return;
            }
        }
    }
}
