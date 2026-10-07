using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // Onda de choque da pancada no chão (design, seção 6): um anel só de fogo que se expande a partir do Oni,
    // sem marca no chão. As chamas, encostadas umas nas outras e sem buraco em nenhum raio, são a faixa que
    // machuca: a faixa laranja embaixo delas ficava bege no chão escuro (conferência do Lote 11).
    // Acerta uma vez quando o ninja está na faixa do anel; o dash atravessa porque o ninja está invulnerável.
    public class ShockwaveRing : MonoBehaviour
    {
        [SerializeField] Sprite[] flameFrames;
        [SerializeField] float flameFrameTime = 0.08f;
        // Na escala 0,5 a chama tem 0,78 de largura e 0,94 de altura, do tamanho da faixa de 0,8 que machuca.
        // A cada 0,45 de arco elas se encostam e se cobrem: sem teto de quantidade, o anel grande não abre buraco.
        [SerializeField] float flameSpacing = 0.45f;
        [SerializeField] float flameScale = 0.5f;
        readonly List<FxSprite> flames = new List<FxSprite>();
        ContactFilter2D filter;
        readonly Collider2D[] hits = new Collider2D[4];

        Vector2 center;
        float speed, maxRadius, thickness, radius;
        int damage;
        bool active;
        bool resolved;

        public bool IsActive => active;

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

            PlaceFlames();
            if (!resolved)
                CheckHit(inner, radius + thickness / 2f);
        }

        // As chamas ficam no meio da faixa, espaçadas pelo arco; o anel cresce e entram chamas novas.
        void PlaceFlames()
        {
            if (flameFrames == null || flameFrames.Length == 0)
                return;
            int count = Mathf.Max(6, Mathf.CeilToInt(2f * Mathf.PI * radius / flameSpacing));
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
