using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Cursor de shuriken (design, seção 4): desenhado pelo jogo numa camada da UI acima de tudo, na mesma escala
    // inteira da tela, com a mira no centro. Trocar só a imagem do cursor do sistema não passa pela câmera do
    // jogo, e cada escala (4x, 6x) pediria um arquivo próprio.
    [RequireComponent(typeof(RectTransform))]
    public class GameCursor : MonoBehaviour
    {
        [SerializeField] RectTransform icon;
        // O giro curto ao atacar; em tempo real, para não travar na pausa do acerto nem na pausa do jogo.
        [SerializeField] float spinDuration = 0.2f;

        Canvas canvas;
        float spinStartedAt = float.NegativeInfinity;

        void Awake()
        {
            canvas = GetComponentInParent<Canvas>();
        }

        void OnEnable() => Cursor.visible = !Application.isFocused;

        // Sem o foco o jogo não desenha o cursor dele, e o do sistema tem de voltar (Tarefa 38).
        void OnApplicationFocus(bool hasFocus) => Cursor.visible = !hasFocus;

        void OnDisable() => Cursor.visible = true;

        void LateUpdate()
        {
            var mouse = Mouse.current;
            if (mouse == null)
                return;

            // Pixel inteiro do Canvas, como o resto da UI: meio pixel borraria o desenho.
            float scale = canvas != null ? canvas.scaleFactor : 1f;
            Vector2 screen = mouse.position.ReadValue();
            icon.anchoredPosition = new Vector2(Mathf.Round(screen.x / scale), Mathf.Round(screen.y / scale));

            if (mouse.leftButton.wasPressedThisFrame)
                spinStartedAt = Time.unscaledTime;
            float t = (Time.unscaledTime - spinStartedAt) / spinDuration;
            icon.localRotation = Quaternion.Euler(0f, 0f, t < 1f ? -360f * t : 0f);
        }
    }
}
