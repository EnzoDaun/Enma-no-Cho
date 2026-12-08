using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Um aviso curto na tela, como "Jogo salvo" (design, seção 3), que some sozinho (tempos na seção 5). Conta pelo tempo
    // sem escala: o aviso aparece também com o jogo parado, e um tempo com escala o deixaria preso na tela.
    [RequireComponent(typeof(Text))]
    public class ScreenNotice : MonoBehaviour
    {
        [SerializeField] float holdDuration = 1.5f;
        [SerializeField] float fadeDuration = 0.5f;

        Text label;
        Color baseColor;
        Coroutine running;

        void Awake()
        {
            label = GetComponent<Text>();
            baseColor = label.color;
            label.enabled = false;
        }

        // Um aviso novo no meio de outro recomeça a contagem: os dois juntos se sobreporiam no mesmo lugar.
        public void Show(string text)
        {
            if (running != null)
                StopCoroutine(running);
            label.text = text;
            running = StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            label.color = baseColor;
            label.enabled = true;
            yield return new WaitForSecondsRealtime(holdDuration);
            for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                label.color = new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * (1f - elapsed / fadeDuration));
                yield return null;
            }
            label.enabled = false;
            running = null;
        }
    }
}
