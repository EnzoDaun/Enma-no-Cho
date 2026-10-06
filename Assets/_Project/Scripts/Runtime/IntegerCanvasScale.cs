using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // Escala o Canvas só em múltiplos inteiros de 320x180, como a Pixel Perfect Camera faz com o mundo.
    // Com escala fracionária a fonte do pacote (grade de 9 px) é rasterizada em tamanhos como 38,4 px
    // e letras finas como o "i" perdem pixels (medido em 2026-10-06, design seção 7).
    [RequireComponent(typeof(CanvasScaler))]
    public class IntegerCanvasScale : MonoBehaviour
    {
        [SerializeField] Vector2Int reference = new Vector2Int(320, 180);

        CanvasScaler scaler;
        Vector2Int lastScreen;

        void Awake()
        {
            scaler = GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            Apply();
        }

        void Update()
        {
            if (Screen.width != lastScreen.x || Screen.height != lastScreen.y)
                Apply();
        }

        void Apply()
        {
            lastScreen = new Vector2Int(Screen.width, Screen.height);
            float fit = Mathf.Min((float)Screen.width / reference.x, (float)Screen.height / reference.y);
            scaler.scaleFactor = Mathf.Max(1, Mathf.FloorToInt(fit));
        }
    }
}
