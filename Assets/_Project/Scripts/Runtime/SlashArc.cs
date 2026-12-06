using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // Quem pode levar golpe. A direção é a do golpe: é ela que empurra o inimigo acertado. O empurrão é
    // quantas vezes o normal de quem leva: a lança empurra longe e o sai pouco (design, seção 5).
    public interface IDamageable
    {
        void TakeDamage(int amount, Vector2 direction, float knockback = 1f);
    }

    // Um golpe de arma do ninja: a área (arco ou faixa), o dano, o empurrão e o desenho (design, seção 4).
    public struct Strike
    {
        public float Reach;
        public float Angle;
        // Maior que zero, a área é uma faixa reta dessa largura, do ninja até o alcance (a estocada da lança).
        public float StripWidth;
        public int Damage;
        public float Knockback;
        public Sprite[] Frames;
        public float EffectAngle;
        public float EffectForward;
        // Só o desenho, sem mudar a área: o giro da lança alcança 1,5 e o CircularSlash desenha ~0,94 de raio.
        // Zero vale 1.
        public float EffectScale;
        // A corrente da kusarigama: em vez dos quadros, um traço do ninja até o alcance, que sai e volta.
        public bool Chain;
    }

    // Arco de corte: gira para a mira e acerta tudo dentro do setor (raio + ângulo) ou, na estocada, da faixa.
    // ponytail: um arco só, reaproveitado a cada golpe; pool só se houver vários ao mesmo tempo.
    public class SlashArc : MonoBehaviour
    {
        // Quem este arco acerta: o do ninja mira Enemy, o do monge mira Player (sem fogo amigo).
        [SerializeField] LayerMask targets;
        // Efeito de corte do conjunto de arte (design, seção 4) dos golpes sem arma (monge e Oni). O aviso antes do
        // golpe é o arco no chão, no GroundMark de quem bate: a linha fraca de antes não seguia a regra dos avisos.
        [SerializeField] SpriteRenderer effect;
        [SerializeField] Sprite[] effectFrames;
        [SerializeField] float effectFrameTime = 0.05f;
        // A corrente: um traço de 1 px, porque o conjunto de arte não tem corrente; só o golpe do ninja usa.
        [SerializeField] LineRenderer chain;
        [SerializeField] float chainOutTime = 0.08f;
        [SerializeField] float chainHoldTime = 0.06f;

        readonly Collider2D[] results = new Collider2D[16];
        readonly List<IDamageable> alreadyHit = new List<IDamageable>();
        ContactFilter2D filter;

        void Awake()
        {
            effect.enabled = false;
            if (chain != null)
                chain.enabled = false;
            filter = ContactFilter2D.noFilter;
            filter.SetLayerMask(targets);
        }

        // O efeito deste componente, para quem monta o golpe com o desenho maior (o corte do Oni).
        public Sprite[] EffectFrames => effectFrames;

        // O golpe do monge: arco com o efeito deste componente.
        public int Swing(Vector2 direction, float radius, float angle, int damage, bool mirrored = false, float scale = 1f)
        {
            var strike = new Strike { Reach = radius, Angle = angle, Damage = damage, Knockback = 1f, Frames = effectFrames };
            return Swing(direction, strike, mirrored, scale);
        }

        // Devolve quantos alvos acertou: quem bate decide se o acerto pausa o jogo e treme a tela.
        public int Swing(Vector2 direction, Strike strike, bool mirrored, float scale)
        {
            transform.right = direction;
            StopAllCoroutines();
            if (chain != null)
                chain.enabled = false;
            Vector2 origin = transform.position;
            float reach = strike.Reach * scale;
            StartCoroutine(strike.Chain ? PlayChain(origin, direction, reach) : PlayEffect(strike, mirrored, scale));

            int count;
            if (strike.StripWidth > 0f)
            {
                // A faixa é uma caixa do ninja até o alcance: a física mede o corpo de quem está nela,
                // e um inimigo de lado, com o centro fora mas o corpo dentro, também leva.
                var center = origin + direction * (reach / 2f);
                float degrees = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                count = Physics2D.OverlapBox(center, new Vector2(reach, strike.StripWidth), degrees, filter, results);
            }
            else
                count = Physics2D.OverlapCircle(origin, reach, filter, results);

            // O mesmo alvo pode ter dois colliders (pés e corpo): cada um leva no máximo um golpe por corte.
            alreadyHit.Clear();
            for (int i = 0; i < count; i++)
            {
                var hit = results[i];
                var toTarget = (Vector2)hit.bounds.center - origin;
                if (strike.StripWidth <= 0f && Vector2.Angle(direction, toTarget) > strike.Angle / 2f)
                    continue;

                var target = hit.GetComponentInParent<IDamageable>();
                if (target == null || alreadyHit.Contains(target))
                    continue;

                alreadyHit.Add(target);
                target.TakeDamage(strike.Damage, direction, strike.Knockback);
            }
            return alreadyHit.Count;
        }

        // Sai até o alcance, segura um instante e volta; o dano já entrou no Swing, como nos outros golpes.
        IEnumerator PlayChain(Vector2 origin, Vector2 direction, float reach)
        {
            chain.positionCount = 2;
            chain.SetPosition(0, origin);
            chain.enabled = true;
            float total = chainOutTime * 2f + chainHoldTime;
            for (float t = 0f; t < total; t += Time.deltaTime)
            {
                float length = t < chainOutTime ? t / chainOutTime
                    : t < chainOutTime + chainHoldTime ? 1f
                    : 1f - (t - chainOutTime - chainHoldTime) / chainOutTime;
                chain.SetPosition(1, origin + direction * (reach * length));
                yield return null;
            }
            chain.enabled = false;
        }

        IEnumerator PlayEffect(Strike strike, bool mirrored, float scale)
        {
            // Espelhar alterna o lado do corte a cada passo do combo.
            effect.flipY = mirrored;
            float drawn = scale * (strike.EffectScale > 0f ? strike.EffectScale : 1f);
            effect.transform.localScale = new Vector3(drawn, drawn, 1f);
            effect.transform.localPosition = new Vector3(strike.EffectForward * scale, 0f, 0f);
            effect.transform.localRotation = Quaternion.Euler(0f, 0f, strike.EffectAngle);
            effect.enabled = true;
            foreach (var frame in strike.Frames)
            {
                effect.sprite = frame;
                yield return new WaitForSeconds(effectFrameTime);
            }
            effect.enabled = false;
        }
    }
}
