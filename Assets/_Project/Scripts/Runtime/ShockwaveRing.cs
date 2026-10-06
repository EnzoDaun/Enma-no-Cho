using UnityEngine;

namespace Game.Runtime
{
    // Onda de choque da pancada no chão (design, seção 6): um anel que se expande a partir do Oni.
    // Acerta uma vez quando o ninja está na faixa do anel; o dash atravessa porque o ninja está invulnerável.
    [RequireComponent(typeof(GroundMark))]
    public class ShockwaveRing : MonoBehaviour
    {
        GroundMark mark;
        ContactFilter2D filter;
        readonly Collider2D[] hits = new Collider2D[4];

        Vector2 center;
        float speed, maxRadius, thickness, radius;
        int damage;
        bool active;
        bool resolved;

        public bool IsActive => active;

        void Awake()
        {
            mark = GetComponent<GroundMark>();
        }

        public void Launch(Vector2 center, float speed, float maxRadius, float thickness, int damage, LayerMask targets)
        {
            this.center = center;
            this.speed = speed;
            this.maxRadius = maxRadius;
            this.thickness = thickness;
            this.damage = damage;
            filter = ContactFilter2D.noFilter;
            filter.SetLayerMask(targets);
            filter.useTriggers = true;
            radius = thickness / 2f;
            resolved = false;
            active = true;
        }

        public void Stop()
        {
            active = false;
            mark.Hide();
        }

        void Update()
        {
            if (!active)
                return;

            radius += speed * Time.deltaTime;
            float inner = radius - thickness / 2f;
            if (inner > maxRadius)
            {
                Stop();
                return;
            }

            mark.ShowRing(center, Mathf.Max(0f, inner), radius + thickness / 2f);
            if (!resolved)
                CheckHit(inner, radius + thickness / 2f);
        }

        void CheckHit(float inner, float outer)
        {
            int count = Physics2D.OverlapCircle(center, outer, filter, hits);
            for (int i = 0; i < count; i++)
            {
                Vector2 point = hits[i].bounds.center;
                float distance = Vector2.Distance(center, point);
                if (distance < inner || distance > outer)
                    continue;

                var victim = hits[i].GetComponentInParent<IDamageable>();
                if (victim == null)
                    continue;

                // Resolvido no primeiro contato com a faixa: atravessar com o dash conta como esquiva,
                // e o anel não volta a acertar o mesmo ninja do lado de dentro.
                victim.TakeDamage(damage, (point - center).normalized);
                resolved = true;
                return;
            }
        }
    }
}
