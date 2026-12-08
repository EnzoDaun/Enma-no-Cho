using System.Collections;
using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Os créditos do final sobem pela tela preta (design, seção 1). Este objeto é a área da tela; o texto é filho dele,
    // ancorado embaixo e com o pivô no topo, para a subida ser a do topo do texto, que é a conta da CreditsScroll.
    public class CreditsRoll : MonoBehaviour
    {
        [SerializeField] RectTransform content;
        // Em unidades do Canvas por segundo, as mesmas da altura da área: o Canvas de pixel tem 180 de altura.
        [SerializeField] float speed = 20f;

        public IEnumerator Roll()
        {
            gameObject.SetActive(true);
            var area = (RectTransform)transform;
            // O texto acabou de ser trocado pelo CreditsText: sem forçar o layout, a altura preferida ainda seria a velha.
            Canvas.ForceUpdateCanvases();
            float textHeight = LayoutUtility.GetPreferredHeight(content);
            content.sizeDelta = new Vector2(content.sizeDelta.x, textHeight);
            var scroll = new CreditsScroll(speed, textHeight, area.rect.height);
            // Tempo com escala: a pausa também para os créditos.
            for (float t = 0f; !scroll.Done(t); t += Time.deltaTime)
            {
                content.anchoredPosition = new Vector2(content.anchoredPosition.x, scroll.Rise(t));
                yield return null;
            }
            gameObject.SetActive(false);
        }
    }
}
