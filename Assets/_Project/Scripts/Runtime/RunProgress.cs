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

        // O que o altar salvou nesta partida (SF-02): renascer volta com isto, e não com o que se pegou depois.
        public static SaveData Saved { get; private set; }
        static bool startInSanctuary;
        public static void RecordDeath() => Deaths++;
        public static void Save(SaveData data) => Saved = data;
        // "Continuar" (design, seção 3): a partida recomeça do save, no santuário; os guardiões vêm do mundo salvo.
        public static void Continue(SaveData data)
        {
            Saved = data;
            PlayerName = data.name;
            Powers = new PowerBook();
            Powers.Restore(data.powers, data.attackPower);
            var before = WorldProgress.DefeatedBefore(data.world);
            if (before.Fujin)
                MarkDefeated(Guardian.Fujin);
            if (before.Raijin)
                MarkDefeated(Guardian.Raijin);
            OpeningSeen = true;
            ControlsHintSeen = true;
            startInSanctuary = true;
        }
        // Só a primeira cena depois do "Continuar" começa no santuário: renascer volta pelo tribunal.
        public static bool TakeSanctuaryStart()
        {
            bool start = startInSanctuary;
            startInSanctuary = false;
            return start;
        }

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
            Saved = null;
            startInSanctuary = false;
        }
    }
}
