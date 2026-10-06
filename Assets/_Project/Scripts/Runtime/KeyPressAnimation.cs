using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // A tecla alterna o desenho solto e o apertado (design, seções 3 e 7): mostrar o "aperte" ensina
    // mais que a tecla parada. Tempo sem escala, para animar também na pausa, que para o tempo.
    [RequireComponent(typeof(Image))]
    public class KeyPressAnimation : MonoBehaviour
    {
        [SerializeField] Sprite released;
        [SerializeField] Sprite pressed;
        [SerializeField] float interval = 0.4f;
        // Teclas que se revezam, como o WASD: cada uma acende na sua vez e só uma por vez.
        // Sozinha (1 vez), a tecla alterna solta e apertada.
        [SerializeField] int turn;
        [SerializeField] int turns = 1;

        Image image;

        void Awake() => image = GetComponent<Image>();

        void Update()
        {
            int step = Mathf.FloorToInt(Time.unscaledTime / interval);
            int cycle = Mathf.Max(2, turns);
            image.sprite = step % cycle == turn ? pressed : released;
        }
    }
}
