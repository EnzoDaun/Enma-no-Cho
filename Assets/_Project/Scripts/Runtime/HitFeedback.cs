using System.Collections;
using UnityEngine;
using UnityEngine.Pool;

namespace Game.Runtime
{
    public enum Sfx { Swing, Hit, Hurt, Death, Dash, Coin }

    // Sensação de golpe (design, seção 4): pausa, flash branco, tremida, fumaça e sons, num lugar só da cena.
    public class HitFeedback : MonoBehaviour
    {
        [SerializeField] CameraShake cameraShake;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioClip swing, hit, hurt, death, dash, coin;
        // O material base é o Sprite-Lit-Default: é para ele que o sprite volta, para continuar recebendo a luz 2D.
        [SerializeField] Material litMaterial;
        [SerializeField] Material flashMaterial;
        [SerializeField] Sprite[] smokeFrames;
        [SerializeField] float smokeFrameTime = 0.08f;

        ObjectPool<SpriteRenderer> smokePool;
        float hitstopEndsAt;
        bool stopped;

        void Awake()
        {
            smokePool = new ObjectPool<SpriteRenderer>(
                () =>
                {
                    var renderer = new GameObject("Smoke").AddComponent<SpriteRenderer>();
                    renderer.sharedMaterial = litMaterial;
                    renderer.sortingOrder = 10;
                    return renderer;
                },
                renderer => renderer.gameObject.SetActive(true),
                renderer => renderer.gameObject.SetActive(false));
        }

        // Desligar no meio da pausa interromperia a corrotina com o jogo congelado.
        void OnDisable()
        {
            stopped = false;
            Time.timeScale = 1f;
        }

        public void Impact(float hitstop, float shakeDuration, float shakeStrength)
        {
            // Acertos sobrepostos estendem a mesma pausa em vez de empilhar várias.
            hitstopEndsAt = Mathf.Max(hitstopEndsAt, Time.unscaledTime + hitstop);
            if (!stopped)
                StartCoroutine(Hitstop());

            if (cameraShake != null)
                cameraShake.Shake(shakeDuration, shakeStrength);
        }

        public void Flash(SpriteRenderer body) => StartCoroutine(FlashOneFrame(body));

        // O brilho do aviso do atirador (design, seção 6): o mesmo clarão branco do golpe, aceso e apagado no ritmo do aviso.
        // A cor do sprite só multiplica, e um tom claro mal aparecia sobre a lanterna vermelha.
        public void Glow(SpriteRenderer body, bool on) => body.sharedMaterial = on ? flashMaterial : litMaterial;

        // O som do golpe é da arma (design, seção 4): pelo enum, as três soariam iguais.
        public void PlayClip(AudioClip clip)
        {
            if (clip != null)
                audioSource.PlayOneShot(clip);
        }

        public void Play(Sfx sound)
        {
            var clip = sound == Sfx.Swing ? swing
                : sound == Sfx.Hit ? hit
                : sound == Sfx.Hurt ? hurt
                : sound == Sfx.Death ? death
                : sound == Sfx.Dash ? dash
                : coin;
            if (clip != null)
                audioSource.PlayOneShot(clip);
        }

        // Devolve quanto a fumaça dura, para quem morreu sumir junto com ela.
        public float SpawnSmoke(Vector2 position)
        {
            var renderer = smokePool.Get();
            renderer.transform.position = position;
            StartCoroutine(PlaySmoke(renderer));
            return smokeFrames.Length * smokeFrameTime;
        }

        IEnumerator Hitstop()
        {
            stopped = true;
            Time.timeScale = 0f;
            while (Time.unscaledTime < hitstopEndsAt)
                yield return null;
            // Pausado no meio do acerto, o tempo fica parado: quem devolve o 1 é o Continuar da pausa.
            Time.timeScale = PauseMenu.IsPaused ? 0f : 1f;
            stopped = false;
        }

        IEnumerator FlashOneFrame(SpriteRenderer body)
        {
            body.sharedMaterial = flashMaterial;
            // O golpe acontece no Update: o quadro do acerto é desenhado branco e o seguinte já volta ao normal.
            yield return null;
            if (body != null)
                body.sharedMaterial = litMaterial;
        }

        IEnumerator PlaySmoke(SpriteRenderer renderer)
        {
            foreach (var frame in smokeFrames)
            {
                renderer.sprite = frame;
                yield return new WaitForSeconds(smokeFrameTime);
            }
            smokePool.Release(renderer);
        }
    }
}
