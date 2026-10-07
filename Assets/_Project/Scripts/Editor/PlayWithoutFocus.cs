using Game.Runtime;
using UnityEditor;
using UnityEngine;

namespace Game.EditorTools
{
    // O Play continua rodando com outra janela na frente (Tarefa 53). Sem isso, o "Run In Background" desligado
    // congela o jogo quando o Unity perde o foco, e o PauseMenu abre a pausa sozinho (Tarefa 38): quem testa
    // não pode usar o computador enquanto o jogo roda. Só no editor: o Player Settings e o build não mudam, e no
    // build a pausa ao perder o foco continua.
    [InitializeOnLoad]
    static class PlayWithoutFocus
    {
        const string MenuPath = "Enma/Rodar sem foco";
        // Preferência desta máquina, fora do repositório, como a do "Começar pelo menu".
        const string PrefKey = "Enma.RunWithoutFocus";

        static PlayWithoutFocus()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static bool Enabled
        {
            get => EditorPrefs.GetBool(PrefKey, false);
            set => EditorPrefs.SetBool(PrefKey, value);
        }

        [MenuItem(MenuPath)]
        static void Toggle()
        {
            Enabled = !Enabled;
            if (EditorApplication.isPlaying)
                Apply();
        }

        [MenuItem(MenuPath, true)]
        static bool ShowCheck()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }

        static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.EnteredPlayMode)
                Apply();
        }

        // O valor de runInBackground muda só neste Play: o do Player Settings fica como está no projeto.
        static void Apply()
        {
            Application.runInBackground = Enabled || PlayerSettings.runInBackground;
            PauseMenu.PauseOnFocusLoss = !Enabled;
        }
    }
}
