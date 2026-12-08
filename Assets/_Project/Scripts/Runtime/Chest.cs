using UnityEngine;

namespace Game.Runtime
{
    // Baú da sala do baú (design, seções 3 e 4): o E abre, e a arma ou o equipável de dentro aparece no chão ao lado.
    // Abrir não equipa: o jogador vê o que ganhou antes de decidir trocar.
    public class Chest : Interactable
    {
        // Um dos dois: a arma (lança, sai, ōdachi, kusarigama) ou o equipável (Bandana, Tabi, Máscara de Oni).
        [SerializeField] WeaponStats contents;
        [SerializeField] WeaponPickup pickupPrefab;
        [SerializeField] ItemStats item;
        [SerializeField] ItemPickup itemPrefab;
        [SerializeField] SpriteRenderer body;
        [SerializeField] Sprite openSprite;
        // A arma cai na célula de chão à direita (design, seção 4): embaixo, o ícone do E dela cobria o baú aberto.
        // O pivô do baú fica nos pés, então o centro da célula vizinha está a 1 tile para o lado e meio para cima.
        [SerializeField] Vector2 dropOffset = new Vector2(1f, 0.5f);

        bool opened;

        public override bool CanInteract => !opened;

        public override void Interact(PlayerController player)
        {
            if (opened)
                return;
            opened = true;
            body.sprite = openSprite;
            // Filha da sala: some com ela, como os monges.
            var at = (Vector2)transform.position + dropOffset;
            if (item != null)
                Instantiate(itemPrefab, at, Quaternion.identity, transform.parent).Show(item);
            else
                Instantiate(pickupPrefab, at, Quaternion.identity, transform.parent).Show(contents);
        }
    }
}
