using UnityEngine;

namespace Game.Runtime
{
    // Arma no chão (design, seção 4): o E troca pela da mão, e a da mão fica aqui, para o jogador poder voltar atrás.
    public class WeaponPickup : Interactable
    {
        [SerializeField] SpriteRenderer body;

        WeaponStats weapon;

        public override bool CanInteract => weapon != null;

        public void Show(WeaponStats shown)
        {
            weapon = shown;
            body.sprite = shown.groundSprite;
        }

        public override void Interact(PlayerController player)
        {
            if (weapon != null)
                Show(player.Equip(weapon));
        }
    }
}
