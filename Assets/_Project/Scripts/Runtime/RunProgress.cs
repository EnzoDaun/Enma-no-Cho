using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Runtime
{
    // O que dura a partida inteira, entre as recargas da cena Game que o Game Over faz.
    // Campo estático porque a recarga destrói todo objeto da cena; volta a zero quando o menu abre.
    public static class RunProgress
    {
        public static int Deaths { get; private set; }

        public static void RecordDeath() => Deaths++;

        // Com o Domain Reload desligado o estático sobreviveria entre um Play e outro do editor.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay()
        {
            Deaths = 0;
            SceneManager.sceneLoaded -= ResetOnMenu;
            SceneManager.sceneLoaded += ResetOnMenu;
        }

        static void ResetOnMenu(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == "MainMenu")
                Deaths = 0;
        }
    }
}
