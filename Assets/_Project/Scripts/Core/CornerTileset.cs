using System;
using System.Collections.Generic;

namespace Game.Core
{
    // Um tileset de cantos da arte própria (design, seções 7 e 8): o meta.json dá, peça a peça (a peça k é o
    // tNN.png com NN = k), o padrão 4x4 dos cantos em volta dela, linha 0 em cima, com os quatro cantos da
    // peça no meio; 255 vale qualquer canto. A escolha não sabe o que os valores querem dizer: serve ao
    // penhasco, à água, à trilha, ao caminho e às nuvens.
    public class CornerTileset
    {
        public const int Any = 255;

        readonly IReadOnlyList<int[]> patterns;

        public CornerTileset(IReadOnlyList<int[]> patterns)
        {
            this.patterns = patterns;
        }

        // corner(x, y) é o valor do canto na grade dos cantos da sala. Entre as peças que casam, ganha a que casa
        // mais valores: as variantes de uma peça só diferem pelos cantos de fora. Sem nenhuma, o tileset não tem
        // como desenhar o tile, e a sala é recusada (design, seção 8).
        public int Piece(Func<int, int, int> corner, int column, int row)
        {
            int best = -1, bestScore = -1;
            for (int k = 0; k < patterns.Count; k++)
            {
                int score = Score(patterns[k], corner, column, row);
                if (score > bestScore)
                {
                    best = k;
                    bestScore = score;
                }
            }
            if (best < 0)
                throw new FormatException($"o tileset não tem peça para o tile na linha {row}, coluna {column} " +
                    $"(cantos {corner(column, row)}{corner(column + 1, row)}{corner(column, row + 1)}{corner(column + 1, row + 1)})");
            return best;
        }

        // Quantos valores o padrão casa, ou -1 se algum não bate. Fora da sala vale o canto da borda mais perto:
        // o planalto e a água continuam além da tela.
        static int Score(int[] pattern, Func<int, int, int> corner, int column, int row)
        {
            int score = 0;
            for (int i = 0; i < 16; i++)
            {
                if (pattern[i] == Any)
                    continue;
                int x = Math.Clamp(column - 1 + i % 4, 0, RoomLayout.CornerWidth - 1);
                int y = Math.Clamp(row - 1 + i / 4, 0, RoomLayout.CornerHeight - 1);
                if (corner(x, y) != pattern[i])
                    return -1;
                score++;
            }
            return score;
        }
    }
}
