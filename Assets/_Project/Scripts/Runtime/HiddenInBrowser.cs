using UnityEngine;

namespace Game.Runtime
{
    // Some do menu quando o jogo roda no navegador (design, seção 3, "Menu"). No WebGL, o Application.Quit para o
    // jogo sem fechar a página, e a tela fica congelada; no editor e no Windows, o botão continua.
    public class HiddenInBrowser : MonoBehaviour
    {
        void Awake()
        {
            if (Application.platform == RuntimePlatform.WebGLPlayer)
                gameObject.SetActive(false);
        }
    }
}
