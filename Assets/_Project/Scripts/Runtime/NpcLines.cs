using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    // A conversa de um NPC do santuário (design, seção 3): o asset é o dono do texto, para mudar uma fala sem tocar no
    // código. {nome} vira o nome do jogador, como nas falas do Enma.
    [CreateAssetMenu(menuName = "Enma/Npc Lines")]
    public class NpcLines : ScriptableObject
    {
        [SerializeField] string displayName;
        [SerializeField] Sprite portrait;
        [SerializeField, TextArea] string[] lines;

        public string DisplayName => displayName;
        public Sprite Portrait => portrait;
        public IReadOnlyList<string> Lines => lines;

        public List<DialogLine> AsDialog()
        {
            var dialog = new List<DialogLine>(lines.Length);
            foreach (var text in lines)
                dialog.Add(new DialogLine(Speaker.Npc, text));
            return dialog;
        }
    }
}
