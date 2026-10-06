using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // Quem pode levar golpe. A direção é a do golpe: é ela que empurra o inimigo acertado.
    public interface IDamageable
    {
        void TakeDamage(int amount, Vector2 direction);
    }

    // Arco de corte: gira para a mira e acerta tudo dentro do setor (raio + ângulo).
    // ponytail: um arco só, reaproveitado a cada golpe; pool só se houver vários ao mesmo tempo.
    [RequireComponent(typeof(LineRenderer))]
    public class SlashArc : MonoBehaviour
    {
        [SerializeField] int segments = 12;
        [SerializeField] float previewAlpha = 0.3f;
        // Quem este arco acerta: o do ninja mira Enemy, o do monge mira Player (sem fogo amigo).
        [SerializeField] LayerMask targets;
        // Efeito de corte do pacote (design, seção 4); a linha fica só para o aviso antes do golpe do monge.
        [SerializeField] SpriteRenderer effect;
        [SerializeField] Sprite[] effectFrames;
        [SerializeField] float effectFrameTime = 0.05f;

        LineRenderer line;
        readonly Collider2D[] results = new Collider2D[16];
        readonly List<IDamageable> alreadyHit = new List<IDamageable>();
        ContactFilter2D filter;

        void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.enabled = false;
            effect.enabled = false;
            filter = ContactFilter2D.noFilter;
            filter.SetLayerMask(targets);
        }

        // Aviso antes do golpe: o arco fraco fica na tela até o Swing.
        public void Preview(Vector2 direction, float radius, float angle)
        {
            transform.right = direction;
            DrawArc(radius, angle);
            SetAlpha(previewAlpha);
            line.enabled = true;
        }

        // Devolve quantos alvos acertou: quem bate decide se o acerto pausa o jogo e treme a tela.
        public int Swing(Vector2 direction, float radius, float angle, int damage, bool mirrored = false, float scale = 1f)
        {
            transform.right = direction;
            line.enabled = false;
            StopAllCoroutines();
            StartCoroutine(PlayEffect(mirrored, scale));

            // O mesmo alvo pode ter dois colliders (pés e corpo): cada um leva no máximo um golpe por corte.
            alreadyHit.Clear();
            Vector2 origin = transform.position;
            float reach = radius * scale;
            int count = Physics2D.OverlapCircle(origin, reach, filter, results);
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
                target.TakeDamage(damage, direction);
            }
            return alreadyHit.Count;
        }

        IEnumerator PlayEffect(bool mirrored, float scale)
        {
            // Espelhar alterna o lado do corte a cada passo do combo.
            effect.flipY = mirrored;
            effect.transform.localScale = new Vector3(scale, scale, 1f);
            effect.enabled = true;
            foreach (var frame in effectFrames)
            {
                effect.sprite = frame;
                yield return new WaitForSeconds(effectFrameTime);
            }
            effect.enabled = false;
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
    }
}
