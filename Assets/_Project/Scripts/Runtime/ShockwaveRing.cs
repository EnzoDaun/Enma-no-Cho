using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // Onda de choque da pancada no chão (design, seção 6): um anel de fogo que se expande a partir do Oni.
    // A faixa laranja do GroundMark continua embaixo, porque é ela a área exata que machuca; as chamas andam
    // em cima dela, no mesmo raio.
    // Acerta uma vez quando o ninja está na faixa do anel; o dash atravessa porque o ninja está invulnerável.
    [RequireComponent(typeof(GroundMark))]
    public class ShockwaveRing : MonoBehaviour
    {
        [SerializeField] Sprite[] flameFrames;
        [SerializeField] float flameFrameTime = 0.08f;
        // Uma chama a cada tanto de arco; pequenas, para o fogo não passar da faixa que machuca.
        [SerializeField] float flameSpacing = 0.5f;
        [SerializeField] float flameScale = 0.35f;
        [SerializeField] int maxFlames = 64;

        GroundMark mark;
        readonly List<FxSprite> flames = new List<FxSprite>();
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
            foreach (var flame in flames)
                flame.Stop();
            flames.Clear();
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
            PlaceFlames();
            if (!resolved)
                CheckHit(inner, radius + thickness / 2f);
        }

        // As chamas ficam no meio da faixa, espaçadas pelo arco; o anel cresce e entram chamas novas.
        void PlaceFlames()
        {
            if (flameFrames == null || flameFrames.Length == 0)
                return;
            int count = Mathf.Clamp(Mathf.CeilToInt(2f * Mathf.PI * radius / flameSpacing), 6, maxFlames);
            while (flames.Count < count)
                flames.Add(FxSprite.Play(flameFrames, flameFrameTime, center, flameScale, loop: true));
            for (int i = 0; i < flames.Count; i++)
            {
                float a = 2f * Mathf.PI * i / flames.Count;
                flames[i].transform.position = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
            }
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
