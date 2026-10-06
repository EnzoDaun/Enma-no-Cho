using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    // Pausa no Esc, com os controles na tela (design, seção 4).
    public class PauseMenu : MonoBehaviour
    {
        // O HitFeedback consulta isto: a pausa do acerto não pode devolver o tempo a 1 com o jogo pausado.
        public static bool IsPaused { get; private set; }

        [SerializeField] InputActionAsset actions;
        [SerializeField] GameObject panel;
        [SerializeField] PlayerController player;
        // Com Game Over ou Vitória na tela, o Esc não abre a pausa por cima deles.
        [SerializeField] GameObject[] blockers;

        InputAction pause;
        bool playerWasEnabled;

        void Awake()
        {
            pause = actions.FindAction("Player/Pause", true);
            panel.SetActive(false);
            IsPaused = false;
        }

        void Update()
        {
            // A ação Pause mora no mapa do ninja, que é desligado no tribunal e na própria pausa:
            // religada aqui, ela continua ouvindo o Esc.
            if (!pause.enabled)
                pause.Enable();

            if (pause.WasPressedThisFrame())
                Toggle();
        }

        void OnDisable()
        {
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
            foreach (var blocker in blockers)
                if (blocker != null && blocker.activeInHierarchy)
                    return true;
            return false;
        }
    }
}
