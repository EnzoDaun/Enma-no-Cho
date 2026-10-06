using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.EditorTools
{
    // O Play começa pela primeira cena do Build Settings (design, seção 8): o Unity começa pela
    // cena aberta, e com a Game aberta o jogo parecia abrir direto na abertura, sem menu.
    [InitializeOnLoad]
    static class PlayFromMainMenu
    {
        const string MenuPath = "Enma/Começar pelo menu";
        // Preferência desta máquina, fora do repositório: desligar para testar uma sala não muda a de ninguém.
        const string PrefKey = "Enma.PlayFromMainMenu";

        static PlayFromMainMenu()
        {
            // A cena inicial não é guardada entre recompilações; reaplicar a cada carga do editor.
            EditorApplication.delayCall += Apply;
            // Reordenar o Build Settings muda qual é a primeira cena.
            EditorBuildSettings.sceneListChanged += Apply;
        }

        static bool Enabled
        {
            get => EditorPrefs.GetBool(PrefKey, true);
            set => EditorPrefs.SetBool(PrefKey, value);
        }

        [MenuItem(MenuPath)]
        static void Toggle()
        {
            Enabled = !Enabled;
            Apply();
        }

        [MenuItem(MenuPath, true)]
        static bool ShowCheck()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }

        static void Apply()
        {
            EditorSceneManager.playModeStartScene = Enabled ? FirstBuildScene() : null;
        }

        // Lida do Build Settings, o dono da ordem das cenas: um caminho escrito aqui ficaria velho ao renomear.
        static SceneAsset FirstBuildScene()
        {
            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled)
                    continue;
                var asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scene.path);
                if (asset != null)
                    return asset;
            }

            Debug.LogWarning("Enma: o Build Settings não tem cena ativa; o Play abre a cena aberta.");
            return null;
        }
    }
}
