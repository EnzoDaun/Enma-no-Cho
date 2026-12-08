using UnityEngine;

namespace Game.Runtime
{
    // As almas que o Oni devorou saem do corpo dele e sobem quando ele cai (design, seção 1). Os números ficam no
    // sistema de partículas (Prefabs/Particles/OniSouls).
    public class DeathSouls : MonoBehaviour
    {
        [SerializeField] ParticleSystem souls;

        IBoss boss;

        void Awake()
        {
            boss = GetComponent<IBoss>();
            boss.Died += OnDied;
        }

        void OnDestroy() => boss.Died -= OnDied;

        void OnDied()
        {
            // Passa para a sala antes de tocar: o chefe se desliga depois da fumaça e apagaria as almas no meio da subida.
            souls.transform.SetParent(transform.parent, true);
            souls.Play();
        }
    }
}
