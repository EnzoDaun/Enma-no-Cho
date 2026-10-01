using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // Quem pode levar golpe: o ninja agora, os inimigos a partir da Tarefa 9.
    public interface IDamageable
    {
        void TakeDamage(int amount);
    }

    // Arco de corte: gira para a mira e acerta tudo dentro do setor (raio + ângulo).
    // ponytail: um arco só, reaproveitado a cada golpe; pool só se houver vários ao mesmo tempo.
    [RequireComponent(typeof(LineRenderer))]
    public class SlashArc : MonoBehaviour
    {
        [SerializeField] float visibleTime = 0.1f;
        [SerializeField] int segments = 12;
        [SerializeField] float previewAlpha = 0.3f;
        // Quem este arco acerta: o do ninja mira Enemy, o do monge mira Player (sem fogo amigo).
        [SerializeField] LayerMask targets;

        LineRenderer line;
        readonly Collider2D[] results = new Collider2D[16];
        readonly List<IDamageable> alreadyHit = new List<IDamageable>();
        ContactFilter2D filter;

        void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.enabled = false;
            filter = ContactFilter2D.noFilter;
            filter.SetLayerMask(targets);
        }

        // Aviso antes do golpe: o mesmo arco, fraco, fica na tela até o Swing.
        public void Preview(Vector2 direction, float radius, float angle)
        {
            transform.right = direction;
            DrawArc(radius, angle);
            StopAllCoroutines();
            SetAlpha(previewAlpha);
            line.enabled = true;
        }

        public void Swing(Vector2 direction, float radius, float angle, int damage)
        {
            transform.right = direction;
            DrawArc(radius, angle);
            StopAllCoroutines();
            SetAlpha(1f);
            StartCoroutine(Flash());

            // O mesmo alvo pode ter dois colliders (pés e corpo): cada um leva no máximo um golpe por corte.
            alreadyHit.Clear();
            Vector2 origin = transform.position;
            int count = Physics2D.OverlapCircle(origin, radius, filter, results);
            for (int i = 0; i < count; i++)
            {
                var hit = results[i];
                var toTarget = (Vector2)hit.bounds.center - origin;
                if (Vector2.Angle(direction, toTarget) > angle / 2f)
                    continue;

                var target = hit.GetComponentInParent<IDamageable>();
                if (target == null || alreadyHit.Contains(target))
                    continue;

                alreadyHit.Add(target);
                target.TakeDamage(damage);
            }
        }

        void DrawArc(float radius, float angle)
        {
            line.positionCount = segments + 1;
            for (int i = 0; i <= segments; i++)
            {
                float a = Mathf.Deg2Rad * Mathf.Lerp(-angle / 2f, angle / 2f, (float)i / segments);
                line.SetPosition(i, new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * radius);
            }
        }

        void SetAlpha(float alpha)
        {
            var color = line.startColor;
            color.a = alpha;
            line.startColor = line.endColor = color;
        }

        IEnumerator Flash()
        {
            line.enabled = true;
            yield return new WaitForSeconds(visibleTime);
            line.enabled = false;
        }
    }
}
