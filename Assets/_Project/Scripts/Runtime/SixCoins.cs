using UnityEngine;

namespace Game.Runtime
{
    // As seis moedas da travessia (design, seção 1), que o Oni solta: pegá-las abre o final (SF-03). Pegam-se com o E,
    // como os itens: fecham a história, e cair nelas andando encerraria o jogo sem o jogador ver o que pegou.
    public class SixCoins : Interactable
    {
        bool taken;

        public override bool CanInteract => !taken;

        public override void Interact(PlayerController player)
        {
            if (taken)
                return;
            taken = true;
            var ending = FindAnyObjectByType<Ending>();
            if (ending != null)
                ending.Play();
            Destroy(gameObject);
        }
    }
}
