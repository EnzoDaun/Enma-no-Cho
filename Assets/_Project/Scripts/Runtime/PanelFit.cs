using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // O painel de controles mede a si mesmo pelos filhos ao ligar: a altura vem da última linha e a largura,
    // do rótulo mais largo. Com o tamanho escrito à mão, a linha "Interagir" entrou e o painel não cresceu:
    // as instâncias da pausa e da Sala 1 guardavam a altura antiga, e o Esc ficou para fora (Tarefa 25).
    [RequireComponent(typeof(RectTransform))]
    public class PanelFit : MonoBehaviour
    {
        // Folga entre a última linha e a borda de baixo, e entre o rótulo mais largo e a borda direita.
        [SerializeField] float bottomPadding = 7f;
        [SerializeField] float rightPadding = 4f;

        void OnEnable() => Fit();

        public void Fit()
        {
            var panel = (RectTransform)transform;
            float bottom = 0f, right = 0f;
            foreach (RectTransform child in panel)
            {
                // Rótulo do tamanho que o texto pede: com a largura fixa, "Interagir" quebrava em duas linhas.
                var label = child.GetComponent<Text>();
                if (label != null)
                    child.sizeDelta = new Vector2(Mathf.Ceil(label.preferredWidth), child.sizeDelta.y);
                bottom = Mathf.Max(bottom, -child.anchoredPosition.y + child.sizeDelta.y);
                right = Mathf.Max(right, child.anchoredPosition.x + child.sizeDelta.x);
            }
            panel.sizeDelta = new Vector2(right + rightPadding, bottom + bottomPadding);
        }
    }
}
