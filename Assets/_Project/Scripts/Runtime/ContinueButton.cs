using Game.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    // "Continuar", no menu (design, seção 3): começa no santuário com o que o altar salvou; sem save, fica desligado.
    [RequireComponent(typeof(Button))]
    public class ContinueButton : MonoBehaviour
    {
        [SerializeField] GameCatalog catalog;
        // As letras que a fonte desenha: o nome salvo passa pela mesma regra do nome escrito na abertura.
        [SerializeField] TextAsset fontCharset;
        [SerializeField] SceneTransition transition;
        [SerializeField] string gameScene = "Game";
        // O botão troca de sprite e não tem o de desligado: sem save, ele fica meio apagado para não parecer clicável.
        [SerializeField] float disabledAlpha = 0.5f;
        SaveData saved;

        void Start()
        {
            saved = SaveFile.Read(c => fontCharset.text.IndexOf(c) >= 0, catalog.Known);
            GetComponent<Button>().interactable = saved != null;
            if (saved == null)
                foreach (var graphic in GetComponentsInChildren<Graphic>())
                    graphic.color = new Color(graphic.color.r, graphic.color.g, graphic.color.b, disabledAlpha);
        }

        public void Continue()
        {
            if (saved == null)
                return;
            RunProgress.Continue(saved);
            transition.LoadScene(gameScene);
        }
    }
}
