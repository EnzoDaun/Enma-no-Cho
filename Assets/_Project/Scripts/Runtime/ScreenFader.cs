using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Único dono da camada preta (design, seção 8): a abertura e a passagem entre salas escurecem e
    // clareiam por aqui. Com dois donos, um apagava o preto na hora e a tela só piscava entre as salas.
    [RequireComponent(typeof(Image))]
    public class ScreenFader : MonoBehaviour
    {
        // Teto do passo do fade. O primeiro quadro depois de recarregar a cena durou 0,37 s (medido em
        // 2026-10-06) e, sem o teto, comia metade do fade do tribunal de uma vez.
        const float MaxStep = 1f / 30f;

        Image overlay;

        void Awake()
        {
            overlay = GetComponent<Image>();
            // A cena nasce preta: quem chega dela é a abertura ou a passagem, e as duas abrem num fade.
            SetBlack();
        }

        public void SetBlack() => overlay.color = Color.black;

        // Tempo sem escala: a passagem entre salas acontece com o jogo parado.
        public IEnumerator FadeTo(float alpha, float duration)
        {
            var start = overlay.color;
            for (float t = 0f; t < duration; t += Mathf.Min(Time.unscaledDeltaTime, MaxStep))
            {
                overlay.color = new Color(start.r, start.g, start.b, Mathf.Lerp(start.a, alpha, t / duration));
                yield return null;
            }
            overlay.color = new Color(start.r, start.g, start.b, alpha);
        }

        // A tela acende na cor e some até ficar transparente; volta ao preto para o próximo escurecer.
        public IEnumerator Flash(Color color, float duration)
        {
            overlay.color = new Color(color.r, color.g, color.b, 1f);
            yield return FadeTo(0f, duration);
            overlay.color = new Color(0f, 0f, 0f, 0f);
        }
    }
}
