using System;
using System.Collections;
using UnityEngine;

namespace Game.Runtime
{
    // O final (design, seção 1): pegar as seis moedas escurece a tela, o roteiro leva ao tribunal e à margem do Sanzu,
    // os créditos sobem e o jogo volta ao menu. Nada aqui grava o save: "Continuar" volta à última sala segura, e dá para
    // enfrentar o Oni de novo (design, seção 3).
    public class Ending : MonoBehaviour
    {
        [SerializeField] PlayerController player;
        [SerializeField] CutscenePlayer cutscene;
        [SerializeField] CutsceneScript script;
        [SerializeField] ScreenFader fader;
        [SerializeField] float fadeOutDuration = 1f;
        // O fim de todo roteiro religa o HUD, porque depois da abertura vem a Sala 1; aqui vêm os créditos na tela preta.
        [SerializeField] GameObject hud;
        [SerializeField] CreditsRoll credits;
        [SerializeField] SceneTransition transition;
        [SerializeField] string menuScene = "MainMenu";

        bool started;

        public void Play()
        {
            // As moedas só se pegam uma vez, mas um segundo pedido no meio do roteiro o recomeçaria do zero.
            if (started)
                return;
            started = true;
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            player.enabled = false;
            yield return fader.FadeTo(1f, fadeOutDuration);

            bool done = false;
            // Desligar no próprio aviso, e não depois do yield: o aviso sai no mesmo quadro em que o HUD volta, e um
            // quadro depois o HUD já teria aparecido sobre o preto.
            Action onDone = () =>
            {
                done = true;
                hud.SetActive(false);
            };
            cutscene.Finished += onDone;
            cutscene.Play(script);
            while (!done)
                yield return null;
            cutscene.Finished -= onDone;

            yield return credits.Roll();
            transition.LoadScene(menuScene);
        }
    }
}
