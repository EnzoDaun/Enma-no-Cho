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
        // Quantos tiles seguidos a porta ocupa, a partir deste: para a direita nas bordas de cima e de baixo, para
        // baixo nas laterais.
        public int Length;

        public Door(int column, int row, DoorSide side, int length = 1)
        {
            Column = column;
            Row = row;
            Side = side;
            Length = length;
        }
    }

    // Standing: de pé, com colisor; Ground: marca no chão, debaixo dos personagens; Over: por cima de outro adereço;
    // Crossing: a ponte ou as pedras sobre a água, sem colisor, e a água coberta por ela deixa passar; Overlay: desenho
    // por cima da água e da parede (a margem molhada), sem colisor, e a água continua bloqueando.
    public enum PropLayer { Standing, Ground, Over, Crossing, Overlay }

    // Um adereço da lista da sala, na posição em pixel da cena aprovada (320x176, (0, 0) no canto de cima à
    // esquerda): x é o centro da tela da arte, e y, o pé (o centro, na marca no chão).
    public struct PropPlacement
    {
        public string Art;
        public int X;
        public int Y;
        public bool Mirrored;
        public PropLayer Layer;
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

        // A grade dos cantos (design, seção 8): o terreno fica nos cantos dos tiles, uma coluna e uma linha a mais
        // que a grade dos tiles. Os valores do terreno são os do meta.json do penhasco.
        public const int CornerWidth = Width + 1;
        public const int CornerHeight = Height + 1;
        public const int Ground = 0, Plateau = 1, Cliff = 2;

        public bool HasCorners => terrain != null;

        // O canto (x, y) fica entre os tiles (x - 1, y - 1) e (x, y): 0 chão, 1 planalto, 2 parede.
        public int Terrain(int x, int y) => terrain[x, y];

        public bool Water(int x, int y) => water[x, y];

        public bool Path(int x, int y) => path[x, y];

        // O tile sai do tileset do caminho se toca um canto de caminho e tem os quatro cantos de chão. Nenhuma peça junta
        // caminho e penhasco: o tile que toca os dois fica com a peça do penhasco (o pé do altar, no pátio aprovado).
        public bool PathTile(int column, int row) =>
            HasCorners && !TouchesWater(column, row) && AllGround(column, row)
            && (path[column, row] || path[column + 1, row] || path[column, row + 1] || path[column + 1, row + 1]);

        // A divisa que as peças de borda desenham entre o chão e o penhasco (MU-09): no meio, na horizontal, e a 1/4 do
        // tile de baixo, na vertical. Medido nas peças de borda dos três mundos e do santuário: na borda de baixo da
        // sala, o chão ocupa as 12 a 13 linhas de cima das 16 da peça.
        public const float RockBottomBand = 0.25f;

        // As partes do tile que o penhasco ocupa, para o colisor: a de cada canto que não é chão. Coordenadas do tile,
        // com a origem embaixo à esquerda e o y para cima.
        public List<(float X, float Y, float W, float H)> RockParts(int column, int row) =>
            Parts(terrain[column, row] != Ground, terrain[column + 1, row] != Ground,
                terrain[column, row + 1] != Ground, terrain[column + 1, row + 1] != Ground, RockBottomBand);

        // A margem da água e das nuvens fica no meio do tile, nas peças de água de cada conjunto.
        public List<(float X, float Y, float W, float H)> WaterParts(int column, int row) =>
            Parts(water[column, row], water[column + 1, row], water[column, row + 1], water[column + 1, row + 1], 0.5f);

        // O tile se divide no meio, na horizontal, e na altura da faixa de baixo; cada parte é do canto dela.
        static List<(float X, float Y, float W, float H)> Parts(bool topLeft, bool topRight, bool bottomLeft, bool bottomRight, float bottomBand)
        {
            var parts = new List<(float X, float Y, float W, float H)>();
            if (topLeft && topRight && bottomLeft && bottomRight)
            {
                parts.Add((0f, 0f, 1f, 1f));
                return parts;
            }
            AddBand(parts, topLeft, topRight, bottomBand, 1f - bottomBand);
            AddBand(parts, bottomLeft, bottomRight, 0f, bottomBand);
            return parts;
        }

        static void AddBand(List<(float X, float Y, float W, float H)> parts, bool left, bool right, float y, float height)
        {
            if (left && right)
                parts.Add((0f, y, 1f, height));
            else if (left)
                parts.Add((0f, y, 0.5f, height));
            else if (right)
                parts.Add((0.5f, y, 0.5f, height));
        }

        // Com a grade dos cantos, um tile bloqueia (colisor e caminho dos inimigos) se algum canto dele não é chão.
        public bool Blocks(int column, int row)
        {
            if (Blocks(tiles[column, row]))
                return true;
            if (!HasCorners)
                return false;
            for (int y = row; y <= row + 1; y++)
                for (int x = column; x <= column + 1; x++)
                    if (terrain[x, y] != Ground || water[x, y])
                        return true;
            return false;
        }

        readonly TileKind[,] tiles;
        int[,] terrain;
        bool[,] water;
        bool[,] path;

        public Door? Entrance { get; private set; }
        // Opcional: a arena só ganha saída quando a sala segura existir (Tarefa 26).
        public Door? Exit { get; private set; }

        public TileKind this[int column, int row] => tiles[column, row];

        public IReadOnlyList<PropPlacement> Props => props;
        readonly List<PropPlacement> props = new List<PropPlacement>();

        public string Tileset { get; private set; }

        // A sala fora dos mundos (o santuário) diz a própria arte: o montador escolhe os tilesets pelo mundo que lista a
        // sala, e sem as linhas o pátio sairia com o penhasco do Mundo 1.
        public string CliffTileset { get; private set; }
        public string PathTileset { get; private set; }
        // A margem do final (SF-03) também fica fora dos mundos e precisa do rio do Sanzu.
        public string WaterTileset { get; private set; }

        // O tamanho em pixel da cena aprovada: a sala inteira, a 16 px por tile.
        public const int PixelsPerTile = 16;
        public const int PixelWidth = Width * PixelsPerTile, PixelHeight = Height * PixelsPerTile;

        // Pixel da cena aprovada -> posição na sala, com a sala centrada na origem. O Grid fica meio tile abaixo
        // (RoomBuilder), por isso o topo da sala é y = 5,5, e não 6: com o 6, todo adereço subiria 8 px.
        public static (float x, float y) PixelToRoom(int px, int py) =>
            ((float)px / PixelsPerTile - Width / 2, Height / 2f - (float)py / PixelsPerTile);

        // Os tiles que uma caixa, em coordenadas da sala, cobre de fato: encostar na divisa não conta. O tile
        // (c, r) vai de x = c - 10 a c - 9 e de y = 4,5 - r a 5,5 - r.
        public static IEnumerable<(int column, int row)> TilesUnder(float xMin, float yMin, float xMax, float yMax)
        {
            int c0 = Math.Max(0, (int)Math.Floor(xMin + Width / 2 - 1) + 1);
            int c1 = Math.Min(Width - 1, (int)Math.Ceiling(xMax + Width / 2) - 1);
            int r0 = Math.Max(0, (int)Math.Floor(Height / 2f - 1 - yMax) + 1);
            int r1 = Math.Min(Height - 1, (int)Math.Ceiling(Height / 2f - yMin) - 1);
            for (int row = r0; row <= r1; row++)
                for (int column = c0; column <= c1; column++)
                    yield return (column, row);
        }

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
            // Sem a grade dos cantos, a sala monta como as da demo; com ela, vem depois de uma linha em branco.
            int listStart = Height + 1 + CornerHeight + 1;
            bool withList = lines.Count > listStart && lines[listStart - 1].Length == 0;
            bool withCorners = (lines.Count == Height + 1 + CornerHeight || withList) && lines[Height].Length == 0;
            if (lines.Count != Height && !withCorners)
                throw new FormatException($"a sala tem {lines.Count} linhas; precisa de {Height}, ou de {Height} mais uma em branco e as {CornerHeight} da grade dos cantos");

            var tiles = new TileKind[Width, Height];
            var layout = new RoomLayout(tiles);
            var entrance = new List<Door>();
            var exit = new List<Door>();
            for (int row = 0; row < Height; row++)
            {
                if (lines[row].Length != Width)
                    throw new FormatException($"a linha {row} tem {lines[row].Length} caracteres; precisa de {Width}");
                for (int column = 0; column < Width; column++)
                {
                    char c = lines[row][column];
                    if (!Legend.TryGetValue(c, out var kind))
                        throw new FormatException($"caractere '{c}' fora da legenda na linha {row}, coluna {column}");
                    if (withCorners && (kind == TileKind.Wall || kind == TileKind.Water))
                        throw new FormatException($"'{c}' na linha {row}, coluna {column}: com a grade dos cantos, parede e água vêm dos cantos");
                    tiles[column, row] = kind;
                    if (kind == TileKind.Entrance)
                        entrance.Add(DoorAt(column, row, "entrada"));
                    else if (kind == TileKind.Exit)
                        exit.Add(DoorAt(column, row, "saída"));
                }
            }
            layout.Entrance = Join(entrance, "entrada");
            layout.Exit = Join(exit, "saída");
            if (withCorners)
            {
                layout.ReadCorners(lines.GetRange(Height + 1, CornerHeight));
                layout.CheckDoorOnGround(layout.Entrance, "entrada");
                layout.CheckDoorOnGround(layout.Exit, "saída");
                if (withList)
                    layout.ReadList(lines.GetRange(listStart, lines.Count - listStart));
                // Sem o tileset do caminho, o ':' sairia com uma peça qualquer.
                if (layout.PathTileset == null)
                    for (int y = 0; y < CornerHeight; y++)
                        for (int x = 0; x < CornerWidth; x++)
                            if (layout.path[x, y])
                                throw new FormatException($"a grade dos cantos tem caminho (':') na linha {y}, coluna {x}, e a lista não tem a linha \"caminho <pasta>\"");
            }
            return layout;
        }

        // A lista depois da grade dos cantos (design, seção 8): "terreno <pasta>" dá à sala um tileset só;
        // "penhasco <pasta>", "caminho <pasta>" e "água <pasta>", os da sala fora dos mundos; cada outra linha é um adereço, "<arte> <x> <y>" em
        // pixel, com as palavras opcionais abaixo.
        void ReadList(List<string> lines)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                int number = i + 1;
                var words = lines[i].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (words.Length == 2 && words[0] == "terreno")
                {
                    Tileset = words[1];
                    continue;
                }
                if (words.Length == 2 && words[0] == "penhasco")
                {
                    CliffTileset = words[1];
                    continue;
                }
                if (words.Length == 2 && words[0] == "caminho")
                {
                    PathTileset = words[1];
                    continue;
                }
                if (words.Length == 2 && words[0] == "água")
                {
                    WaterTileset = words[1];
                    continue;
                }
                if (words.Length < 3 || !int.TryParse(words[1], out int x) || !int.TryParse(words[2], out int y))
                    throw new FormatException($"a linha {number} da lista precisa de \"<arte> <x> <y>\": \"{lines[i]}\"");
                if (x < 0 || x > PixelWidth || y < 0 || y > PixelHeight)
                    throw new FormatException($"o adereço da linha {number} da lista, em ({x}, {y}), fica fora da sala de {PixelWidth}x{PixelHeight} px");

                var prop = new PropPlacement { Art = words[0], X = x, Y = y, Layer = PropLayer.Standing };
                for (int w = 3; w < words.Length; w++)
                {
                    if (words[w] == "espelhado")
                        prop.Mirrored = true;
                    else if (words[w] == "chão")
                        prop.Layer = PropLayer.Ground;
                    else if (words[w] == "acima")
                        prop.Layer = PropLayer.Over;
                    else if (words[w] == "passagem")
                        prop.Layer = PropLayer.Crossing;
                    else if (words[w] == "sobre")
                        prop.Layer = PropLayer.Overlay;
                    else
                        throw new FormatException($"a palavra \"{words[w]}\" na linha {number} da lista não é espelhado, chão, acima, passagem nem sobre");
                }
                props.Add(prop);
            }

            // O tileset único é de 16 peças, como o da água: não tem a parede do penhasco.
            if (Tileset != null)
                for (int y = 0; y < CornerHeight; y++)
                    for (int x = 0; x < CornerWidth; x++)
                        if (terrain[x, y] == Plateau)
                            throw new FormatException($"com terreno {Tileset}, a sala tem um tileset só e não aceita planalto ('^'); há um na linha {y}, coluna {x} dos cantos");
        }

        // A abertura das salas aprovadas tem até 3 tiles; mais que isso é erro no texto.
        const int MaxDoorLength = 3;

        // Os tiles de uma porta, na ordem da leitura (de cima para baixo, da esquerda para a direita), viram uma porta
        // só se ficam na mesma borda e seguidos. Dois pedaços seriam duas portas, e a sala tem uma de cada.
        static Door? Join(List<Door> doorTiles, string name)
        {
            if (doorTiles.Count == 0)
                return null;
            var first = doorTiles[0];
            for (int i = 1; i < doorTiles.Count; i++)
            {
                var t = doorTiles[i];
                bool along = first.Side == DoorSide.Top || first.Side == DoorSide.Bottom
                    ? t.Row == first.Row && t.Column == first.Column + i
                    : t.Column == first.Column && t.Row == first.Row + i;
                if (t.Side != first.Side || !along)
                    throw new FormatException($"a sala tem mais de uma {name}");
            }
            if (doorTiles.Count > MaxDoorLength)
                throw new FormatException($"a {name} tem {doorTiles.Count} tiles; a porta vai de 1 até {MaxDoorLength} tiles seguidos");
            return new Door(first.Column, first.Row, first.Side, doorTiles.Count);
        }

        // Porta encostada no penhasco ou na água levaria para dentro da rocha: cada tile dela precisa dos quatro
        // cantos de chão.
        void CheckDoorOnGround(Door? door, string name)
        {
            if (!door.HasValue)
                return;
            var d = door.Value;
            bool across = d.Side == DoorSide.Top || d.Side == DoorSide.Bottom;
            for (int i = 0; i < d.Length; i++)
            {
                int column = d.Column + (across ? i : 0), row = d.Row + (across ? 0 : i);
                if (!AllGround(column, row) || TouchesWater(column, row))
                    throw new FormatException($"a {name} na linha {row}, coluna {column} precisa dos quatro cantos de chão");
            }
        }

        void ReadCorners(List<string> lines)
        {
            terrain = new int[CornerWidth, CornerHeight];
            water = new bool[CornerWidth, CornerHeight];
            path = new bool[CornerWidth, CornerHeight];
            for (int y = 0; y < CornerHeight; y++)
            {
                if (lines[y].Length != CornerWidth)
                    throw new FormatException($"a linha {y} da grade dos cantos tem {lines[y].Length} caracteres; precisa de {CornerWidth}");
                for (int x = 0; x < CornerWidth; x++)
                {
                    char c = lines[y][x];
                    if (c == '^')
                        terrain[x, y] = Plateau;
                    else if (c == '~')
                        water[x, y] = true;
                    else if (c == ':')
                        path[x, y] = true;
                    else if (c != '.')
                        throw new FormatException($"caractere '{c}' fora da legenda dos cantos (. ^ ~ :) na linha {y}, coluna {x}");
                }
            }

            // A parede do penhasco ocupa as duas linhas de tiles abaixo da borda: é o canto de chão logo abaixo de
            // um de planalto.
            for (int y = 1; y < CornerHeight; y++)
                for (int x = 0; x < CornerWidth; x++)
                    if (terrain[x, y] != Plateau && terrain[x, y - 1] == Plateau)
                        terrain[x, y] = Cliff;

            // Nenhuma peça junta água e penhasco: o tile que toca a água precisa dos quatro cantos de chão.
            for (int row = 0; row < Height; row++)
                for (int column = 0; column < Width; column++)
                    if (TouchesWater(column, row) && !AllGround(column, row))
                        throw new FormatException($"o tile na linha {row}, coluna {column} toca a água e o penhasco; entre os dois precisa ficar chão");
        }

        bool TouchesWater(int column, int row) =>
            water[column, row] || water[column + 1, row] || water[column, row + 1] || water[column + 1, row + 1];

        bool AllGround(int column, int row) =>
            terrain[column, row] == Ground && terrain[column + 1, row] == Ground && terrain[column, row + 1] == Ground && terrain[column + 1, row + 1] == Ground;

        // A porta fica na borda e fora dos cantos: é o lado dela que diz onde a sala vizinha encosta.
        static Door DoorAt(int column, int row, string name)
        {
            bool left = column == 0, right = column == Width - 1, top = row == 0, bottom = row == Height - 1;
            int sides = (left ? 1 : 0) + (right ? 1 : 0) + (top ? 1 : 0) + (bottom ? 1 : 0);
            if (sides != 1)
                throw new FormatException($"a {name} na linha {row}, coluna {column} precisa estar na borda, fora dos cantos");
            var side = left ? DoorSide.Left : right ? DoorSide.Right : top ? DoorSide.Top : DoorSide.Bottom;
            return new Door(column, row, side);
        }
    }
}
