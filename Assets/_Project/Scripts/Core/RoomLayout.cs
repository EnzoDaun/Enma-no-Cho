using System;
using System.Collections.Generic;

namespace Game.Core
{
    public enum TileKind { Wall, Floor, Water, Entrance, Exit, Pillar, Statue, SpiritFlame, Lantern, LanceChest, SaiChest }

    public enum DoorSide { Left, Right, Top, Bottom }

    public struct Door
    {
        public int Column;
        public int Row;
        public DoorSide Side;

        public Door(int column, int row, DoorSide side)
        {
            Column = column;
            Row = row;
            Side = side;
        }
    }

    // O formato de uma sala lido do texto dela (design, seção 8): um caractere por tile, a linha 0 em cima.
    // A legenda vive só aqui; quem monta a sala pergunta o tipo de cada tile, e não o caractere.
    public class RoomLayout
    {
        // O tamanho da tela em tiles (design, seção 4): a sala cabe inteira na câmera fixa.
        public const int Width = 20;
        public const int Height = 11;

        static readonly Dictionary<char, TileKind> Legend = new Dictionary<char, TileKind>
        {
            { '#', TileKind.Wall },
            { '.', TileKind.Floor },
            { '~', TileKind.Water },
            { 'E', TileKind.Entrance },
            { 'S', TileKind.Exit },
            { 'P', TileKind.Pillar },
            { 'T', TileKind.Statue },
            { 'F', TileKind.SpiritFlame },
            { 'L', TileKind.Lantern },
            // Os dois baús da sala do baú (design, seção 3): o número diz a arma de dentro.
            { '1', TileKind.LanceChest },
            { '2', TileKind.SaiChest },
        };

        // Se o tipo bloqueia o caminho dos inimigos (design, seção 8). Só o chão deixa passar: a água e as
        // paredes têm colisor no tilemap, as portas ficam fechadas enquanto há inimigo, e todo adereço tem
        // colisor sólido na layer Wall (conferido nos prefabs em 2026-10-07).
        public static bool Blocks(TileKind kind) => kind != TileKind.Floor;

        readonly TileKind[,] tiles;

        public Door? Entrance { get; private set; }
        // Opcional: a arena só ganha saída quando a sala segura existir (Tarefa 26).
        public Door? Exit { get; private set; }

        public TileKind this[int column, int row] => tiles[column, row];

        RoomLayout(TileKind[,] tiles)
        {
            this.tiles = tiles;
        }

        public static RoomLayout Parse(string text)
        {
            var lines = new List<string>(text.Replace("\r", "").Split('\n'));
            // Uma quebra de linha no fim do arquivo não é uma linha da sala.
            while (lines.Count > 0 && lines[lines.Count - 1].Length == 0)
                lines.RemoveAt(lines.Count - 1);
            if (lines.Count != Height)
                throw new FormatException($"a sala tem {lines.Count} linhas; precisa de {Height}");

            var tiles = new TileKind[Width, Height];
            var layout = new RoomLayout(tiles);
            for (int row = 0; row < Height; row++)
            {
                if (lines[row].Length != Width)
                    throw new FormatException($"a linha {row} tem {lines[row].Length} caracteres; precisa de {Width}");
                for (int column = 0; column < Width; column++)
                {
                    char c = lines[row][column];
                    if (!Legend.TryGetValue(c, out var kind))
                        throw new FormatException($"caractere '{c}' fora da legenda na linha {row}, coluna {column}");
                    tiles[column, row] = kind;
                    if (kind == TileKind.Entrance)
                        layout.Entrance = DoorAt(column, row, layout.Entrance, "entrada");
                    else if (kind == TileKind.Exit)
                        layout.Exit = DoorAt(column, row, layout.Exit, "saída");
                }
            }
            return layout;
        }

        // A porta fica na borda e fora dos cantos: é o lado dela que diz onde a sala vizinha encosta.
        static Door DoorAt(int column, int row, Door? existing, string name)
        {
            if (existing.HasValue)
                throw new FormatException($"a sala tem mais de uma {name}");
            bool left = column == 0, right = column == Width - 1, top = row == 0, bottom = row == Height - 1;
            int sides = (left ? 1 : 0) + (right ? 1 : 0) + (top ? 1 : 0) + (bottom ? 1 : 0);
            if (sides != 1)
                throw new FormatException($"a {name} na linha {row}, coluna {column} precisa estar na borda, fora dos cantos");
            var side = left ? DoorSide.Left : right ? DoorSide.Right : top ? DoorSide.Top : DoorSide.Bottom;
            return new Door(column, row, side);
        }
    }
}
