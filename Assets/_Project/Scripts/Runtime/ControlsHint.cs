using Game.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    // Painel da primeira sala (design, seção 3): mover, atacar e esquivar, e cada linha some quando o
    // jogador faz a ação. Ensinar fazendo, e não só com um texto na tela.
    public class ControlsHint : MonoBehaviour
    {
        // A ordem é a do painel e a das linhas abaixo.
        const int Move = 0, Attack = 1, Dash = 2;

        [SerializeField] InputActionAsset actions;
        [SerializeField] RoomController room;
        [SerializeField] GameFlow flow;
        // O painel é filho deste objeto: o componente continua lendo a sala com o painel escondido.
        [SerializeField] GameObject panel;
        [SerializeField] GameObject[] rows = new GameObject[3];

        readonly TutorialChecklist checklist = new TutorialChecklist(3);
        InputAction move, attack, dash;

        void Awake()
        {
            var map = actions.FindActionMap("Player", true);
            move = map.FindAction("Move", true);
            attack = map.FindAction("Attack", true);
            dash = map.FindAction("Dash", true);
            room.Cleared += checklist.Finish;
            panel.SetActive(false);
        }

        void OnDestroy() => room.Cleared -= checklist.Finish;

        void Update()
        {
            // Uma vez por partida: depois de renascer, quem já viu o painel não o vê de novo.
            if (checklist.IsFinished || (RunProgress.ControlsHintSeen && !panel.activeSelf))
            {
                panel.SetActive(false);
                enabled = false;
                return;
            }

            // Escondido na passagem: o nome da sala é o que aparece enquanto a tela abre.
            bool show = room.isActiveAndEnabled && !flow.InPassage;
            if (show && !panel.activeSelf)
                RunProgress.MarkControlsHintSeen();
            panel.SetActive(show);
            if (!show)
                return;

            // Com o ninja desligado o mapa dele está desligado e as ações leem zero: nada é marcado.
            if (move.ReadValue<Vector2>() != Vector2.zero)
                checklist.Mark(Move);
            if (attack.WasPressedThisFrame())
                checklist.Mark(Attack);
            if (dash.WasPressedThisFrame())
                checklist.Mark(Dash);

            for (int i = 0; i < rows.Length; i++)
                rows[i].SetActive(!checklist.IsDone(i));
        }
    }
}
