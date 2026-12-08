using Game.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Runtime
{
    // O que dura a partida inteira, entre as recargas da cena Game que o Game Over faz.
    // Campo estático porque a recarga destrói todo objeto da cena; volta ao início quando o menu abre.
    public enum Guardian { Fujin, Raijin, Oni }

    public static class RunProgress
    {
        // O que o mestre ensinou e o que vai no botão direito (SA-06): vale a partida inteira, até o SF-01 salvar.
        public static PowerBook Powers { get; private set; } = new PowerBook();

        static readonly System.Collections.Generic.HashSet<Guardian> defeated = new System.Collections.Generic.HashSet<Guardian>();

        // A BossReward grava o guardião que caiu; o mestre lê para saber o que ensinar.
        public static void MarkDefeated(Guardian guardian) => defeated.Add(guardian);
        public static bool Defeated(Guardian guardian) => defeated.Contains(guardian);

        public static int Deaths { get; private set; }

        // Até o save existir (Tarefa 27), o nome vive só enquanto dura a partida.
        public static string PlayerName { get; private set; } = Game.Core.PlayerName.Default;

        // A abertura só toca em jogo novo: o "Renascer" recarrega a cena e não pode repeti-la.
        public static bool OpeningSeen { get; private set; }

        // O painel de controles da Sala 1 aparece só na primeira entrada da partida (design, seção 3).
        public static bool ControlsHintSeen { get; private set; }

        public static void RecordDeath() => Deaths++;

        public static void MarkControlsHintSeen() => ControlsHintSeen = true;

        public static void SetPlayerName(string name) => PlayerName = name;

        public static void MarkOpeningSeen() => OpeningSeen = true;

        // Com o Domain Reload desligado o estático sobreviveria entre um Play e outro do editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay()
        {
            Reset();
            SceneManager.sceneLoaded -= ResetOnMenu;
            SceneManager.sceneLoaded += ResetOnMenu;
        }

        // "Nova jornada" sai do menu: abrir o menu começa uma partida limpa.
        static void ResetOnMenu(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "MainMenu")
                Reset();
        }

        static void Reset()
        {
            Deaths = 0;
            PlayerName = Game.Core.PlayerName.Default;
            OpeningSeen = false;
            ControlsHintSeen = false;
            Powers = new PowerBook();
            defeated.Clear();
        }
    }
}
