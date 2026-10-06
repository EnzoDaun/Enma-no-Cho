using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // A tecla alterna solta e apertada (design, seções 3 e 7): mostrar o "aperte" ensina mais que a
    // tecla parada. Tempo sem escala, porque o painel aparece com o jogo parado na passagem.
    [RequireComponent(typeof(Image))]
    public class KeyPressAnimation : MonoBehaviour
    {
        [SerializeField] Sprite released;
        // Só o mouse tem desenho apertado próprio (o botão aceso). A tecla apertada é a solta descida
        // 1 px: o desenho apertado da folha escurece a letra, e a troca de cor fazia a tecla piscar.
        [SerializeField] Sprite pressed;
        [SerializeField] float interval = 0.4f;
        // Teclas que se revezam, como o WASD: cada uma acende na sua vez e só uma por vez.
        // Sozinha (1 vez), a tecla alterna solta e apertada.
        [SerializeField] int turn;
        [SerializeField] int turns = 1;

        Image image;
        RectTransform rect;
        Vector2 restPosition;

        void Awake()
        {
            image = GetComponent<Image>();
            rect = (RectTransform)transform;
            restPosition = rect.anchoredPosition;
        }

        void Update()
        {
            int step = Mathf.FloorToInt(Time.unscaledTime / interval);
            int cycle = Mathf.Max(2, turns);
            bool down = step % cycle == turn;
            if (pressed != null)
                image.sprite = down ? pressed : released;
            else
                rect.anchoredPosition = restPosition + (down ? Vector2.down : Vector2.zero);
        }

        // Desligado (a pausa mostra a lista parada), a tecla volta solta ao lugar.
        void OnDisable()
        {
            if (rect == null)
                return;
            image.sprite = released;
            rect.anchoredPosition = restPosition;
        }
    }
}
