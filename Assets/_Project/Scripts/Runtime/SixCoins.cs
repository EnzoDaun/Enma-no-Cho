using UnityEngine;

namespace Game.Runtime
{
    // As seis moedas da travessia (design, seção 1), que o Oni solta: pegá-las abre o final. Até o final existir
    // (SF-03), abrem a Vitória da demo. Pegam-se com o E, como os itens: fecham a história, e cair nelas andando
    // encerraria o jogo sem o jogador ver o que pegou.
    public class SixCoins : Interactable
    {
        bool taken;

        public override bool CanInteract => !taken;

        public override void Interact(PlayerController player)
        {
            if (taken)
                return;
            taken = true;
            var flow = FindAnyObjectByType<GameFlow>();
            if (flow != null)
                flow.ShowVictory();
            Destroy(gameObject);
        }
    }
}
