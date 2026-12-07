using UnityEngine;

namespace Game.Runtime
{
    // As falas de um NPC do santuário (design, seção 1), num asset editável fora do código: o nome que aparece na
    // caixa, o retrato e as falas, na ordem.
    [CreateAssetMenu(menuName = "Enma/Npc Lines")]
    public class NpcLines : ScriptableObject
    {
        public string displayName;
        public Sprite portrait;
        [TextArea] public string[] lines;
    }
}
