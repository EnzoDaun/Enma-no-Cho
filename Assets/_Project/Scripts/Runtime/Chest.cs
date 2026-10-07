using UnityEngine;

namespace Game.Runtime
{
    // Baú da sala do baú (design, seções 3 e 4): o E abre, e a arma de dentro aparece no chão ao lado.
    // Abrir não equipa: o jogador vê a arma antes de decidir trocar.
    public class Chest : Interactable
    {
        [SerializeField] WeaponStats contents;
        [SerializeField] WeaponPickup pickupPrefab;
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
            var pickup = Instantiate(pickupPrefab, (Vector2)transform.position + dropOffset, Quaternion.identity, transform.parent);
            pickup.Show(contents);
        }
    }
}
