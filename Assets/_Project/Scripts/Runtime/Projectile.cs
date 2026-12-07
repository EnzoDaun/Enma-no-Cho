using UnityEngine;
using UnityEngine.Pool;

namespace Game.Runtime
{
    // O projétil único do jogo (design, seção 8): o shuriken do ninja, a bola de fogo do atirador e o leque do
    // Oni. Voa em linha reta e some no primeiro alvo ou parede, voltando ao pool. A camada que ele acerta é de
    // quem atira: sem isso, a bola de fogo do atirador acertaria os outros inimigos.
    public class Projectile : MonoBehaviour
    {
        // Como quem atira descreve o tiro; o desenho vem de quem atira, e não de um prefab por tipo.
        public struct Shot
        {
            public Sprite[] Frames;
            public float FrameTime;
            public float Speed;
            public int Damage;
            public float Knockback;
            public LayerMask Targets;
            // Raio do corpo do tiro, em unidades: é o que encosta no alvo e na parede.
            public float Radius;
            // Graus por segundo: o shuriken gira; a bola de fogo aponta para onde voa (0).
            public float Spin;
            public float Scale;
        }

        // Paredes, pilares e água ficam todos na camada Wall: o lago da Sala 2 também segura o tiro.
        // Ligar e desligar ficam fora do pool: o Renascer destrói o que estava guardado, e ligar um objeto
        // destruído dentro do Get daria exceção antes de dar para descartá-lo.
        static readonly ObjectPool<Projectile> pool = new ObjectPool<Projectile>(Create, null, null, null, false);
        // Os que voam agora: o Fūton apaga os que miram o ninja perto dele.
        static readonly System.Collections.Generic.List<Projectile> flying = new System.Collections.Generic.List<Projectile>();
        static Material unlit;
        static int wallMask;

        SpriteRenderer sprite;
        readonly Collider2D[] hits = new Collider2D[4];
        ContactFilter2D filter;
        Shot shot;
        Vector2 direction;
        float startedAt;
        float diesAt;
        bool live;

        // Longe o bastante para atravessar qualquer sala: um tiro que não acha parede não fica no ar para sempre.
        const float Lifetime = 4f;

        public static Projectile Fire(Shot shot, Vector2 from, Vector2 direction)
        {
            Projectile p;
            // O Renascer recarrega a cena e destrói o que estava guardado: esses saem do pool como nulos.
            do
                p = pool.Get();
            while (p == null);
            p.gameObject.SetActive(true);
            p.Launch(shot, from, direction.normalized);
            return p;
        }

        static Projectile Create()
        {
            var go = new GameObject("Projectile");
            var p = go.AddComponent<Projectile>();
            p.sprite = go.AddComponent<SpriteRenderer>();
            // Sem luz 2D, como os efeitos: no tom índigo, o tiro sumiria no chão escuro.
            if (unlit == null)
                unlit = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            p.sprite.sharedMaterial = unlit;
            p.sprite.sortingOrder = 6;
            return p;
        }

        void Launch(Shot next, Vector2 from, Vector2 dir)
        {
            shot = next;
            direction = dir;
            if (wallMask == 0)
                wallMask = LayerMask.GetMask("Wall");
            filter = ContactFilter2D.noFilter;
            filter.SetLayerMask(shot.Targets | wallMask);
            transform.position = from;
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
            float scale = shot.Scale > 0f ? shot.Scale : 1f;
            transform.localScale = new Vector3(scale, scale, 1f);
            sprite.sprite = shot.Frames[0];
            startedAt = Time.time;
            diesAt = Time.time + Lifetime;
            live = true;
            flying.Add(this);
        }

        void Update()
        {
            if (!live)
                return;
            if (Time.time >= diesAt)
            {
                Release();
                return;
            }

            transform.position += (Vector3)(direction * (shot.Speed * Time.deltaTime));
            if (shot.Spin != 0f)
                transform.Rotate(0f, 0f, shot.Spin * Time.deltaTime);
            if (shot.Frames.Length > 1)
            {
                int frame = Mathf.FloorToInt((Time.time - startedAt) / Mathf.Max(0.01f, shot.FrameTime));
                sprite.sprite = shot.Frames[frame % shot.Frames.Length];
            }

            int count = Physics2D.OverlapCircle(transform.position, shot.Radius, filter, hits);
            for (int i = 0; i < count; i++)
            {
                // A sala inteira tem um gatilho na camada Default; ele não está no filtro, mas os gatilhos
                // dos inimigos estão, e contam como corpo.
                bool wall = ((1 << hits[i].gameObject.layer) & wallMask) != 0;
                if (!wall)
                {
                    var victim = hits[i].GetComponentInParent<IDamageable>();
                    if (victim == null)
                        continue;
                    victim.TakeDamage(shot.Damage, direction, shot.Knockback);
                }
                Release();
                return;
            }
        }

        // Apaga os tiros que acertam targets num raio de center; devolve quantos. O shuriken do ninja não mira o
        // ninja e fica no ar.
        public static int Erase(Vector2 center, float radius, LayerMask targets)
        {
            int erased = 0;
            for (int i = flying.Count - 1; i >= 0; i--)
            {
                var p = flying[i];
                if (p == null)
                {
                    flying.RemoveAt(i);
                    continue;
                }
                if ((p.shot.Targets & targets) == 0 || ((Vector2)p.transform.position - center).sqrMagnitude > radius * radius)
                    continue;
                p.Release();
                erased++;
            }
            return erased;
        }

        void Release()
        {
            if (!live)
                return;
            live = false;
            flying.Remove(this);
            gameObject.SetActive(false);
            pool.Release(this);
        }
    }
}
