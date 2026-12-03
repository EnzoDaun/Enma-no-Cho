using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // O golpe em círculo (design, seção 6): o círculo no chão enche pelo tempo do aviso e, quando o golpe sai, acerta
    // quem estiver dentro. O explosivo, os raios do Raijin (CH-03) e o Raiton (SA-06) usam este mesmo componente,
    // cada um com a camada que acerta e o efeito dele; quando o golpe sai é de quem usa.
    [RequireComponent(typeof(GroundMark))]
    public class CircleStrike : MonoBehaviour
    {
        // O do explosivo e o do Raijin miram Player; o do Raiton mira Enemy (sem fogo amigo).
        [SerializeField] LayerMask targets;
        [SerializeField] Sprite[] effectFrames;
        [SerializeField] float effectFrameTime = 0.08f;
        // O desenho cobre o círculo: a explosão tem 40 px, 2,5 unidades, e o círculo do explosivo, 1,25 de raio.
        [SerializeField] float effectScale = 1f;

        readonly Collider2D[] results = new Collider2D[16];
        readonly List<IDamageable> alreadyHit = new List<IDamageable>();
        GroundMark mark;
        ContactFilter2D filter;
        Vector2 center;
        float radius;

        void Awake()
        {
            mark = GetComponent<GroundMark>();
            filter = ContactFilter2D.noFilter;
            filter.SetLayerMask(targets);
        }

        public void Show(Vector2 at, float circleRadius, float duration)
        {
            center = at;
            radius = circleRadius;
            mark.ShowCircle(at, circleRadius, duration);
        }

        public void Hide() => mark.Hide();

        // Devolve quantos alvos acertou. O ninja no dash não leva: quem decide é o TakeDamage dele.
        public int Strike(int damage)
        {
            mark.Hide();
            // Acima da fumaça (ordem 10): o explosivo morre na explosão, e a fumaça da morte, no mesmo ponto, a cobria.
            if (effectFrames != null && effectFrames.Length > 0)
                FxSprite.Play(effectFrames, effectFrameTime, center, effectScale, sortingOrder: 11);
            int count = Physics2D.OverlapCircle(center, radius, filter, results);
            // O mesmo alvo pode ter dois colliders (pés e corpo): cada um leva no máximo um golpe.
            alreadyHit.Clear();
            for (int i = 0; i < count; i++)
            {
                var target = results[i].GetComponentInParent<IDamageable>();
                if (target == null || alreadyHit.Contains(target))
                    continue;
                alreadyHit.Add(target);
                target.TakeDamage(damage, (Vector2)results[i].bounds.center - center);
            }
            return alreadyHit.Count;
        }
    }
}
