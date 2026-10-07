using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    // Pausa no Esc, com os controles na tela (design, seção 4).
    public class PauseMenu : MonoBehaviour
    {
        // O HitFeedback consulta isto: a pausa do acerto não pode devolver o tempo a 1 com o jogo pausado.
        public static bool IsPaused { get; private set; }

        // Só o editor desliga, pelo "Enma/Rodar sem foco" (Tarefa 53), para quem testa poder usar o computador
        // com o jogo rodando atrás. No build fica ligado: trocar de janela no meio da luta pausa o jogo.
        public static bool PauseOnFocusLoss = true;

        [SerializeField] InputActionAsset actions;
        [SerializeField] GameObject panel;
        [SerializeField] PlayerController player;
        // Com Game Over ou Vitória na tela, o Esc não abre a pausa por cima deles.
        [SerializeField] GameObject[] blockers;
        // Pausar na passagem entre salas devolveria o tempo a 1 no Continuar, com o nome da sala ainda na tela.
        [SerializeField] GameFlow flow;

        // Mapa próprio (design, seção 8): desligar o ninja, no tribunal ou na própria pausa,
        // desliga o mapa dele inteiro; se a pausa morasse lá, o Esc pararia de funcionar.
        InputActionMap pauseMap;
        InputAction pause;
        bool playerWasEnabled;

        void Awake()
        {
            pauseMap = actions.FindActionMap("Pause", true);
            pause = pauseMap.FindAction("Pause", true);
            panel.SetActive(false);
            IsPaused = false;
        }

        void OnEnable() => pauseMap.Enable();

        void Update()
        {
            if (pause.WasPressedThisFrame())
                Toggle();
        }

        // Trocar de janela no meio da luta abre a pausa: com o runInBackground desligado o jogo congela
        // sem ela, e o jogador volta direto no golpe do Oni. Só abre, nunca alterna: pelo Toggle, quem já
        // tinha pausado e trocou de janela voltaria com o jogo rodando.
        void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && PauseOnFocusLoss && !IsPaused && !Blocked())
                Pause();
        }

        void OnDisable()
        {
            pauseMap.Disable();
            // Trocar de cena com o jogo pausado não pode deixar a próxima cena congelada.
            if (IsPaused)
                Time.timeScale = 1f;
            IsPaused = false;
        }

        public void Toggle()
        {
            if (IsPaused)
                Resume();
            else if (!Blocked())
                Pause();
        }

        public void Resume()
        {
            if (!IsPaused)
                return;

            IsPaused = false;
            Time.timeScale = 1f;
            panel.SetActive(false);
            player.enabled = playerWasEnabled;
        }

        void Pause()
        {
            IsPaused = true;
            // O ninja desliga para o clique dos botões não virar golpe; volta como estava (no tribunal, desligado).
            playerWasEnabled = player.enabled;
            player.enabled = false;
            Time.timeScale = 0f;
            panel.SetActive(true);
        }

        bool Blocked()
        {
            if (flow != null && flow.InPassage)
                return true;
            foreach (var blocker in blockers)
                if (blocker != null && blocker.activeInHierarchy)
                    return true;
            return false;
        }
    }
}
