using UnityEngine;

namespace Game.Runtime
{
    // Moeda no chão (design, seção 4): encostar pega, sem o E. Apertar uma tecla por moeda no meio da luta
    // atrapalharia, e o E fica para o que pede decisão (baú, ferreiro, NPC, santuário).
    [RequireComponent(typeof(Collider2D))]
    public class Coin : MonoBehaviour
    {
        // A Coin2 girando (design, seção 4): parada e quadrada, a moeda antiga não se lia como moeda.
        [SerializeField] SpriteRenderer body;
        [SerializeField] Sprite[] frames;
        [SerializeField] float frameTime = 0.12f;

        // O ninja tem dois colliders (pés e corpo): sem a trava, uma moeda contaria duas vezes.
        bool taken;

        void Update()
        {
            if (frames.Length > 0)
                body.sprite = frames[Mathf.FloorToInt(Time.time / frameTime) % frames.Length];
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.attachedRigidbody != null ? other.attachedRigidbody.GetComponent<PlayerController>() : null;
            if (taken || player == null)
                return;
            taken = true;
            player.Wallet.Add(1);
            var feedback = FindAnyObjectByType<HitFeedback>();
            if (feedback != null)
                feedback.Play(Sfx.Coin);
            Destroy(gameObject);
        }
    }
}
