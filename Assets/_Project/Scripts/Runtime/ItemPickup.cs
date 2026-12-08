using UnityEngine;

namespace Game.Runtime
{
    // Equipável ou amuleto no chão (design, seção 4). O E põe o equipável num espaço e deixa aqui o que saiu, como a
    // troca de arma; o amuleto soma e some, porque não ocupa espaço.
    public class ItemPickup : Interactable
    {
        [SerializeField] SpriteRenderer body;
        [SerializeField] ItemStats item;

        public ItemStats Item => item;

        public override bool CanInteract => item != null;

        ScreenNotice notice;

        void Awake()
        {
            if (item != null)
                Show(item);
            // O item vive nos prefabs das salas, que não apontam para a cena: o aviso é achado nela.
            notice = FindAnyObjectByType<ScreenNotice>(FindObjectsInactive.Include);
        }

        public void Show(ItemStats shown)
        {
            item = shown;
            body.sprite = shown.groundSprite;
        }

        public override void Interact(PlayerController player)
        {
            if (item == null)
                return;
            // Sem o aviso, o jogador pegava o item sem saber o que tinha mudado (design, seção 4).
            if (notice != null)
                notice.Show(item.Description);
            if (item.amulet)
            {
                player.AddAmulet(item);
                Destroy(gameObject);
                return;
            }
            var left = player.PickUp(item);
            if (left != null)
                Show(left);
            else
                Destroy(gameObject);
        }
    }
}
