using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Runtime
{
    [RequireComponent(typeof(CanvasGroup))]
    public class SceneTransition : MonoBehaviour
    {
        [SerializeField] float fadeDuration = 0.5f;

        CanvasGroup fade;

        // Não volta a false: com LoadSceneMode.Single este objeto é destruído quando a cena nova carrega.
        bool isTransitioning;

        void Awake()
        {
            fade = GetComponent<CanvasGroup>();
            fade.alpha = 0f;
            fade.blocksRaycasts = false;
        }

        public void LoadScene(string sceneName)
        {
            if (isTransitioning)
                return;

            // Uma pausa de acerto interrompida pela troca de cena deixaria a cena nova congelada.
            Time.timeScale = 1f;
            isTransitioning = true;
            StartCoroutine(FadeAndLoad(sceneName));
        }

        public void Quit() => Application.Quit();

        IEnumerator FadeAndLoad(string sceneName)
        {
            fade.blocksRaycasts = true;

            // Tempo sem escala: o fade continua mesmo com o jogo pausado (timeScale 0).
            for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.unscaledDeltaTime)
            {
                fade.alpha = Mathf.Clamp01(elapsed / fadeDuration);
                yield return null;
            }

            fade.alpha = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}
