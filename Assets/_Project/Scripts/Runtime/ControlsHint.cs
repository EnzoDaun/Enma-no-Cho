using UnityEngine;

namespace Game.Runtime
{
    // Painel da primeira sala (design, seção 3): todos os comandos, animados, por alguns segundos na
    // primeira entrada da partida, e some sozinho. A lista curta e com prazo não pede ação para sumir.
    public class ControlsHint : MonoBehaviour
    {
        [SerializeField] RoomController room;
        [SerializeField] GameFlow flow;
        // O painel é filho deste objeto: o componente continua lendo a sala com o painel escondido.
        [SerializeField] GameObject panel;
        [SerializeField] float duration = 6f;

        float hideAt = float.PositiveInfinity;

        void Awake() => panel.SetActive(false);

        void Update()
        {
            if (panel.activeSelf)
            {
                // Tempo de jogo: a pausa congela o prazo, e o painel não some com o jogo parado.
                if (Time.time >= hideAt)
                {
                    panel.SetActive(false);
                    enabled = false;
                }
                return;
            }

            // Uma vez por partida: depois de renascer, quem já viu o painel não o vê de novo.
            if (RunProgress.ControlsHintSeen)
            {
                enabled = false;
                return;
            }

            // Só depois da passagem: enquanto a tela abre, o que aparece é o nome do mundo.
            if (room.isActiveAndEnabled && !flow.InPassage)
            {
                RunProgress.MarkControlsHintSeen();
                panel.SetActive(true);
                hideAt = Time.time + duration;
            }
        }
    }
}
