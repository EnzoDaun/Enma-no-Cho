using System.Collections.Generic;

namespace Game.Core
{
    // A fala de um NPC que muda com o nível de alguma coisa, como o ferreiro com o nível da arma. O máximo do nível mora
    // em outro asset (o PlayerStats): se ele subir sem fala nova, a última se repete, em vez de o índice sair da lista.
    public static class LinePerLevel
    {
        public static string Pick(IReadOnlyList<string> lines, int level)
        {
            if (lines == null || lines.Count == 0)
                return "";
            int index = level < 0 ? 0 : level >= lines.Count ? lines.Count - 1 : level;
            return lines[index];
        }
    }
}
