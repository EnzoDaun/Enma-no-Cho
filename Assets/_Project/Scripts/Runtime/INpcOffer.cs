using System;

namespace Game.Runtime
{
    // O que um NPC do santuário oferece depois das falas (design, seção 5): a forja do ferreiro, a troca do mestre.
    // Fica ao lado do NpcTalk, no prefab do NPC; done devolve o ninja ao jogo, e sem ele o ninja ficaria parado.
    public interface INpcOffer
    {
        void Offer(PlayerController player, DialogBox dialog, NpcLines lines, Action done);
    }
}
