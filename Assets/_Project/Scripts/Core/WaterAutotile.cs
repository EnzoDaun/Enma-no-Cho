using System;

namespace Game.Core
{
    // Qual célula da TilesetWater cada tile de água usa (design, seção 7): lagos com as peças do lago
    // 3x3 roxo (c13 a c15, linhas 6 a 8), canais com as cápsulas (c16 e a linha 9) e as curvas sem arco
    // do molde decorativo (os cantos c17 e c20 das linhas 6 e 9).
    // Decide pela vizinhança de 8: com só 4 vizinhos, o canto de um lago e a curva de um canal são iguais
    // (água a leste e ao sul); o que separa os dois é a diagonal entre esses lados.
    public static class WaterAutotile
    {
        // isWater(coluna, linha), com a linha 0 em cima, como no texto da sala.
        public static string Piece(Func<int, int, bool> isWater, int column, int row)
        {
            bool n = isWater(column, row - 1), s = isWater(column, row + 1);
            bool e = isWater(column + 1, row), w = isWater(column - 1, row);
            bool ne = isWater(column + 1, row - 1), nw = isWater(column - 1, row - 1);
            bool se = isWater(column + 1, row + 1), sw = isWater(column - 1, row + 1);

            if (n && s && e && w)
                return ne && nw && se && sw ? "c14_r7" : Refuse(column, row, "canto côncavo dentro do lago, e a folha não tem canto interno");

            // Margem reta: as duas diagonais do lado de dentro também precisam de água.
            if (!n && e && s && w)
                return se && sw ? "c14_r6" : Refuse(column, row, "margem de cima com a diagonal de dentro seca (canto côncavo)");
            if (n && e && !s && w)
                return ne && nw ? "c14_r8" : Refuse(column, row, "margem de baixo com a diagonal de dentro seca (canto côncavo)");
            if (n && e && s && !w)
                return ne && se ? "c13_r7" : Refuse(column, row, "margem esquerda com a diagonal de dentro seca (canto côncavo)");
            if (n && !e && s && w)
                return nw && sw ? "c15_r7" : Refuse(column, row, "margem direita com a diagonal de dentro seca (canto côncavo)");

            // Dois lados vizinhos: com a diagonal entre eles é canto de lago; sem ela, curva de canal.
            if (!n && e && s && !w)
                return se ? "c13_r6" : "c17_r6";
            if (!n && !e && s && w)
                return sw ? "c15_r6" : "c20_r6";
            if (n && e && !s && !w)
                return ne ? "c13_r8" : "c17_r9";
            if (n && !e && !s && w)
                return nw ? "c15_r8" : "c20_r9";

            if (n && s && !e && !w)
                return "c16_r7";
            if (e && w && !n && !s)
                return "c14_r9";
            if (s && !n && !e && !w)
                return "c16_r6";
            if (n && !s && !e && !w)
                return "c16_r8";
            if (e && !n && !s && !w)
                return "c13_r9";
            if (w && !n && !s && !e)
                return "c15_r9";

            // Sem vizinho de água: a célula que parece um ponto de água (c16_r9) é um buraco de terra.
            return Refuse(column, row, "água isolada, e a folha não tem peça para ela");
        }

        static string Refuse(int column, int row, string why) =>
            throw new FormatException($"água sem peça na folha na coluna {column}, linha {row}: {why}");
    }
}
