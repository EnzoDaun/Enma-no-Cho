using System.Collections;
using UnityEngine;

namespace Game.Runtime
{
    // Música por lugar (design, seção 7): troca com fade curto; pedir a faixa que já toca não reinicia,
    // senão passar da Sala 1 para a Sala 2 recomeçaria a mesma música.
    [RequireComponent(typeof(AudioSource))]
    public class MusicPlayer : MonoBehaviour
    {
        [SerializeField] AudioClip startClip;
        [SerializeField] float volume = 0.6f;
        [SerializeField] float fadeDuration = 0.5f;

        AudioSource source;
        AudioClip target;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            source.loop = true;
            source.playOnAwake = false;
            source.volume = 0f;
        }

        void Start()
        {
            if (startClip != null)
                Play(startClip);
        }

        public void Play(AudioClip clip)
        {
            if (clip == null || clip == target)
                return;

            target = clip;
            StopAllCoroutines();
            StartCoroutine(FadeTo(clip));
        }

        // Silêncio (o "escuro e em silêncio" da abertura): some com fade e esquece a faixa,
        // para que pedir a mesma música depois volte a tocá-la.
        public void Stop()
        {
            target = null;
            StopAllCoroutines();
            StartCoroutine(FadeOut());
        }

        IEnumerator FadeOut()
        {
            float start = source.volume;
            for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                source.volume = Mathf.Lerp(start, 0f, t / fadeDuration);
                yield return null;
            }
            source.volume = 0f;
            source.Stop();
        }

        // Tempo real: a música continua trocando com o jogo pausado ou na pausa do acerto.
        IEnumerator FadeTo(AudioClip clip)
        {
            float start = source.volume;
            for (float t = 0f; t < fadeDuration && source.isPlaying; t += Time.unscaledDeltaTime)
            {
                source.volume = Mathf.Lerp(start, 0f, t / fadeDuration);
                yield return null;
            }

            source.clip = clip;
            source.Play();
            for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                source.volume = Mathf.Lerp(0f, volume, t / fadeDuration);
                yield return null;
            }
            source.volume = volume;
        }
    }
}
