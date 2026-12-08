using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // Um efeito de quadros do conjunto de arte (fogo, fumaça, poeira) num ponto: toca uma vez e se guarda, ou
    // fica em laço até alguém mandar parar. Os avisos do Oni e o golpe do monge usam todos este mesmo,
    // reaproveitado: criar e destruir um objeto por chama do anel pesaria a cada pancada.
    public class FxSprite : MonoBehaviour
    {
        static readonly Stack<FxSprite> pool = new Stack<FxSprite>();
        // Sem luz 2D, como os avisos no chão: com a luz, a fumaça e o fogo sumiam no tom índigo da sala.
        static Material unlit;

        SpriteRenderer sprite;
        Sprite[] frames;
        float frameTime;
        float startedAt;
        bool loop;

        // Ordem de desenho acima do chão e das marcas de aviso, abaixo da UI. O ângulo vira o desenho (o corte de onde
        // sai a lâmina do Fujin aponta para a mira) e é sempre gravado: o efeito volta da pilha com o giro do uso anterior.
        public static FxSprite Play(Sprite[] frames, float frameTime, Vector2 position, float scale = 1f, bool loop = false, int sortingOrder = 5, float angle = 0f)
        {
            FxSprite fx = null;
            // O Renascer recarrega a cena e destrói o que estava guardado: esses saem da pilha como nulos.
            while (pool.Count > 0 && fx == null)
                fx = pool.Pop();
            if (fx == null)
            {
                var go = new GameObject("Fx");
                fx = go.AddComponent<FxSprite>();
                fx.sprite = go.AddComponent<SpriteRenderer>();
                if (unlit == null)
                    unlit = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
                fx.sprite.sharedMaterial = unlit;
            }
            fx.frames = frames;
            fx.frameTime = frameTime;
            fx.loop = loop;
            fx.startedAt = Time.time;
            fx.transform.position = position;
            fx.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            fx.transform.localScale = new Vector3(scale, scale, 1f);
            fx.sprite.sortingOrder = sortingOrder;
            fx.sprite.sprite = frames[0];
            fx.gameObject.SetActive(true);
            return fx;
        }

        public void Stop()
        {
            if (!gameObject.activeSelf)
                return;
            gameObject.SetActive(false);
            pool.Push(this);
        }

        void Update()
        {
            int frame = Mathf.FloorToInt((Time.time - startedAt) / frameTime);
            if (!loop && frame >= frames.Length)
            {
                Stop();
                return;
            }
            sprite.sprite = frames[frame % frames.Length];
        }
    }
}
