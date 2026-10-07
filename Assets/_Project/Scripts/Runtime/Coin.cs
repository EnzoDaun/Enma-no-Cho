using UnityEngine;

namespace Game.Runtime
{
    // Moeda no chão (design, seção 4): encostar pega, sem o E. Apertar uma tecla por moeda no meio da luta
    // atrapalharia, e o E fica para o que pede decisão (baú, ferreiro, NPC, santuário).
    [RequireComponent(typeof(Collider2D))]
    public class Coin : MonoBehaviour
    {
        // O ninja tem dois colliders (pés e corpo): sem a trava, uma moeda contaria duas vezes.
        bool taken;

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
