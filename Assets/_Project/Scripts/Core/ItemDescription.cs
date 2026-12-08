using System.Collections.Generic;

namespace Game.Core
{
    // O efeito de um equipável ou amuleto em texto (design, seção 4): sai dos números do asset, que são os donos deles,
    // e por isso a descrição nunca desmente o que o item soma. A ordem é a do painel do ninja na pausa.
    public static class ItemDescription
    {
        public static string Effect(AttributeBonus bonus)
        {
            var parts = new List<string>();
            Add(parts, "Vida máxima", bonus.Health);
            Add(parts, "Ki máximo", bonus.Ki);
            Add(parts, "Força", bonus.Strength);
            Add(parts, "Velocidade", bonus.Speed);
            return string.Join(", ", parts);
        }

        // Zero não entra: a máscara não mexe na Vida, e "Vida máxima +0" seria ruído. Entre o nome e o número, o espaço
        // inseparável: a linha da pausa quebra, e "Velocidade" numa linha com "-1" na outra não se lê.
        static void Add(List<string> parts, string label, int value)
        {
            if (value != 0)
                parts.Add(label + "\u00A0" + (value > 0 ? "+" : "") + value);
        }
    }
}
