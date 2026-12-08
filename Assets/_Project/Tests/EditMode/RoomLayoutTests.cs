using System;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class RoomLayoutTests
    {
        // Uma sala 20x11 de chão com borda de parede; cada teste troca alguns caracteres.
        static char[][] EmptyRoom()
        {
            var rows = new char[RoomLayout.Height][];
            for (int r = 0; r < RoomLayout.Height; r++)
            {
                rows[r] = new char[RoomLayout.Width];
                for (int c = 0; c < RoomLayout.Width; c++)
                {
                    bool border = r == 0 || c == 0 || r == RoomLayout.Height - 1 || c == RoomLayout.Width - 1;
                    rows[r][c] = border ? '#' : '.';
                }
            }
            return rows;
        }

        static string Text(char[][] rows)
        {
            var lines = new string[rows.Length];
            for (int i = 0; i < rows.Length; i++)
                lines[i] = new string(rows[i]);
            return string.Join("\n", lines);
        }

        [Test]
        public void ReadsEachCharacterAsATileKind()
        {
            var rows = EmptyRoom();
            rows[3][4] = '~';
            rows[3][5] = 'P';
            rows[3][6] = 'T';
            rows[3][7] = 'F';
            rows[3][8] = 'L';
            var room = RoomLayout.Parse(Text(rows));
            Assert.AreEqual(TileKind.Wall, room[0, 0], "'#' deveria ser parede");
            Assert.AreEqual(TileKind.Floor, room[1, 1], "'.' deveria ser chão");
            Assert.AreEqual(TileKind.Water, room[4, 3], "'~' deveria ser água");
            Assert.AreEqual(TileKind.Pillar, room[5, 3], "'P' deveria ser pilar");
            Assert.AreEqual(TileKind.Statue, room[6, 3], "'T' deveria ser estátua");
            Assert.AreEqual(TileKind.SpiritFlame, room[7, 3], "'F' deveria ser chama espiritual");
            Assert.AreEqual(TileKind.Lantern, room[8, 3], "'L' deveria ser lanterna");
            rows[4][4] = '1';
            rows[4][5] = '2';
            room = RoomLayout.Parse(Text(rows));
            Assert.AreEqual(TileKind.LanceChest, room[4, 4], "'1' deveria ser o baú da lança");
            Assert.AreEqual(TileKind.SaiChest, room[5, 4], "'2' deveria ser o baú do sai");
        }

        [Test]
        public void RoomOutsideTwentyByEleven_IsRefused()
        {
            var tooShort = EmptyRoom();
            Array.Resize(ref tooShort, RoomLayout.Height - 1);
            Assert.Throws<FormatException>(() => RoomLayout.Parse(Text(tooShort)), "sala com 10 linhas deveria ser recusada");

            var tooWide = EmptyRoom();
            tooWide[5] = (new string(tooWide[5]) + ".").ToCharArray();
            Assert.Throws<FormatException>(() => RoomLayout.Parse(Text(tooWide)), "linha com 21 caracteres deveria ser recusada");
        }

        [Test]
        public void UnknownCharacter_IsRefused()
        {
            var rows = EmptyRoom();
            rows[4][4] = 'x';
            Assert.Throws<FormatException>(() => RoomLayout.Parse(Text(rows)), "caractere fora da legenda deveria ser recusado");
        }

        [Test]
        public void FindsEntranceAndExitWithTheirSides()
        {
            var rows = EmptyRoom();
            rows[5][0] = 'E';
            rows[0][17] = 'S';
            var room = RoomLayout.Parse(Text(rows));
            Assert.IsTrue(room.Entrance.HasValue, "a entrada deveria ser achada");
            Assert.AreEqual(0, room.Entrance.Value.Column, "a entrada está na coluna 0");
            Assert.AreEqual(5, room.Entrance.Value.Row, "a entrada está na linha 5");
            Assert.AreEqual(DoorSide.Left, room.Entrance.Value.Side, "a entrada na coluna 0 fica à esquerda");
            Assert.IsTrue(room.Exit.HasValue, "a saída deveria ser achada");
            Assert.AreEqual(17, room.Exit.Value.Column, "a saída está na coluna 17");
            Assert.AreEqual(DoorSide.Top, room.Exit.Value.Side, "a saída na linha 0 fica em cima");
        }

        [Test]
        public void RoomWithEntranceAndNoExit_HasNoExit()
        {
            var rows = EmptyRoom();
            rows[RoomLayout.Height - 1][9] = 'E';
            var room = RoomLayout.Parse(Text(rows));
            Assert.IsTrue(room.Entrance.HasValue, "a entrada deveria ser achada");
            Assert.AreEqual(DoorSide.Bottom, room.Entrance.Value.Side, "a entrada na última linha fica embaixo");
            Assert.IsFalse(room.Exit.HasValue, "sala sem 'S' não deveria ter saída (a arena só ganha saída na Tarefa 26)");
        }

        [Test]
        public void DoorOutsideTheBorder_IsRefused()
        {
            var inside = EmptyRoom();
            inside[5][5] = 'S';
            Assert.Throws<FormatException>(() => RoomLayout.Parse(Text(inside)), "porta no meio da sala deveria ser recusada");

            var corner = EmptyRoom();
            corner[0][0] = 'E';
            Assert.Throws<FormatException>(() => RoomLayout.Parse(Text(corner)), "porta no canto não tem lado e deveria ser recusada");
        }

        // A abertura das salas aprovadas tem até 3 tiles (a Sala 2 entra por 2, embaixo): os tiles seguidos de
        // porta na mesma borda são uma porta só, que começa no primeiro.
        [Test]
        public void DoorOfTwoTiles_IsOneDoorWithLengthTwo()
        {
            var rows = EmptyRoom();
            rows[RoomLayout.Height - 1][9] = 'E';
            rows[RoomLayout.Height - 1][10] = 'E';
            var room = RoomLayout.Parse(Text(rows));
            Assert.AreEqual(9, room.Entrance.Value.Column, "a porta começa no primeiro tile, o da esquerda");
            Assert.AreEqual(RoomLayout.Height - 1, room.Entrance.Value.Row);
            Assert.AreEqual(DoorSide.Bottom, room.Entrance.Value.Side);
            Assert.AreEqual(2, room.Entrance.Value.Length, "dois tiles seguidos são uma porta de comprimento 2");

            var side = EmptyRoom();
            side[5][RoomLayout.Width - 1] = 'S';
            side[6][RoomLayout.Width - 1] = 'S';
            var right = RoomLayout.Parse(Text(side));
            Assert.AreEqual(5, right.Exit.Value.Row, "na borda lateral, a porta começa no tile de cima");
            Assert.AreEqual(2, right.Exit.Value.Length);
        }

        [Test]
        public void DoorOfOneTile_HasLengthOne()
        {
            var rows = EmptyRoom();
            rows[5][0] = 'E';
            Assert.AreEqual(1, RoomLayout.Parse(Text(rows)).Entrance.Value.Length, "as portas da demo continuam com um tile");
        }

        [Test]
        public void DoorLongerThanThreeTiles_IsRefused()
        {
            var rows = EmptyRoom();
            for (int c = 8; c < 12; c++)
                rows[0][c] = 'S';
            var error = Assert.Throws<FormatException>(() => RoomLayout.Parse(Text(rows)), "porta de 4 tiles");
            StringAssert.Contains("até 3", error.Message, "a recusa diz o limite");
        }

        [Test]
        public void DoorSplitInTwo_IsRefused()
        {
            var rows = EmptyRoom();
            rows[0][8] = 'S';
            rows[0][10] = 'S';
            var error = Assert.Throws<FormatException>(() => RoomLayout.Parse(Text(rows)), "dois pedaços na mesma borda");
            StringAssert.Contains("mais de uma saída", error.Message);
        }

        // Uma porta encostada no penhasco levaria para dentro da rocha.
        [Test]
        public void DoorOnRock_IsRefused()
        {
            var tiles = FloorRoom();
            tiles[0][5] = 'S';
            var error = Assert.Throws<FormatException>(() => RoomLayout.Parse(WithCorners(tiles, WithCorner(PlateauCorners, 5, 0, '^'))), "porta com um canto de planalto");
            StringAssert.Contains("linha 0, coluna 5", error.Message, "a recusa aponta o tile");
        }

        // A sala com a grade dos cantos (design, seção 8): os tiles de chão, uma linha em branco e os 12x21 cantos.
        static string WithCorners(char[][] tileRows, params string[] cornerRows) => Text(tileRows) + "\n\n" + string.Join("\n", cornerRows);

        static char[][] FloorRoom()
        {
            var rows = EmptyRoom();
            foreach (var row in rows)
                for (int c = 0; c < row.Length; c++)
                    row[c] = '.';
            return rows;
        }

        // O planalto nos cantos das colunas 4 a 6 e das linhas 2 e 3.
        static readonly string[] PlateauCorners =
        {
            ".....................",
            ".....................",
            "....^^^..............",
            "....^^^..............",
            ".....................",
            ".....................",
            ".....................",
            ".....................",
            ".....................",
            ".....................",
            ".....................",
            ".....................",
        };

        static string[] WithCorner(string[] rows, int x, int y, char c)
        {
            var copy = (string[])rows.Clone();
            copy[y] = copy[y].Substring(0, x) + c + copy[y].Substring(x + 1);
            return copy;
        }

        [Test]
        public void RoomWithoutCorners_IsReadAsToday()
        {
            var room = RoomLayout.Parse(Text(EmptyRoom()));
            Assert.IsFalse(room.HasCorners, "as salas da demo não têm a grade dos cantos");
            Assert.IsFalse(room.Blocks(1, 1), "o chão deixa passar, como hoje");
            Assert.IsTrue(room.Blocks(0, 0), "a parede bloqueia, como hoje");
        }

        [Test]
        public void ReadsTheCornerGrid()
        {
            var room = RoomLayout.Parse(WithCorners(FloorRoom(), WithCorner(PlateauCorners, 12, 8, '~')));
            Assert.IsTrue(room.HasCorners);
            Assert.AreEqual(RoomLayout.Plateau, room.Terrain(5, 2), "'^' é planalto");
            Assert.AreEqual(RoomLayout.Ground, room.Terrain(10, 6), "'.' é chão");
            Assert.IsTrue(room.Water(12, 8), "'~' é água");
            Assert.IsFalse(room.Water(10, 6), "'.' não é água");
            Assert.AreEqual(TileKind.Floor, room[5, 5], "a grade dos tiles continua lida");
        }

        [Test]
        public void CornerGridOutOfShape_IsRefused()
        {
            var shortGrid = PlateauCorners.Take(11).ToArray();
            Assert.Throws<FormatException>(() => RoomLayout.Parse(WithCorners(FloorRoom(), shortGrid)), "11 linhas de cantos");
            var narrow = (string[])PlateauCorners.Clone();
            narrow[5] = narrow[5].Substring(1);
            Assert.Throws<FormatException>(() => RoomLayout.Parse(WithCorners(FloorRoom(), narrow)), "uma linha de 20 cantos");
            var error = Assert.Throws<FormatException>(() => RoomLayout.Parse(WithCorners(FloorRoom(), WithCorner(PlateauCorners, 7, 9, '#'))), "'#' fora da legenda dos cantos");
            StringAssert.Contains("linha 9, coluna 7", error.Message);
        }

        // Com a grade dos cantos, parede e água vêm só dela.
        [Test]
        public void WallOrWaterInTheTileGrid_IsRefusedWithCorners()
        {
            var walled = FloorRoom();
            walled[0][0] = '#';
            Assert.Throws<FormatException>(() => RoomLayout.Parse(WithCorners(walled, PlateauCorners)), "'#' na grade dos tiles");
            var flooded = FloorRoom();
            flooded[5][5] = '~';
            Assert.Throws<FormatException>(() => RoomLayout.Parse(WithCorners(flooded, PlateauCorners)), "'~' na grade dos tiles");
        }

        // A parede do penhasco ocupa as duas linhas de tiles abaixo da borda: o canto de chão logo abaixo de um de
        // planalto vira parede.
        [Test]
        public void GroundCornerRightBelowThePlateau_BecomesCliff()
        {
            var room = RoomLayout.Parse(WithCorners(FloorRoom(), PlateauCorners));
            Assert.AreEqual(RoomLayout.Plateau, room.Terrain(5, 3), "a última linha de planalto");
            Assert.AreEqual(RoomLayout.Cliff, room.Terrain(5, 4), "logo abaixo dela, parede");
            Assert.AreEqual(RoomLayout.Ground, room.Terrain(5, 5), "abaixo da parede, chão");
            Assert.AreEqual(RoomLayout.Ground, room.Terrain(3, 4), "ao lado da parede, chão");
            Assert.AreEqual(RoomLayout.Ground, room.Terrain(5, 1), "acima do planalto, chão");
        }

        [Test]
        public void TileBlocks_WhenAnyCornerIsNotGround()
        {
            var tiles = FloorRoom();
            tiles[10][9] = 'E';
            var room = RoomLayout.Parse(WithCorners(tiles, WithCorner(PlateauCorners, 12, 8, '~')));
            Assert.IsTrue(room.Blocks(3, 2), "um canto de planalto");
            Assert.IsTrue(room.Blocks(5, 2), "os quatro de planalto");
            Assert.IsTrue(room.Blocks(5, 3), "1ª linha da parede");
            Assert.IsTrue(room.Blocks(5, 4), "2ª linha da parede");
            Assert.IsFalse(room.Blocks(5, 5), "abaixo da parede, os quatro cantos de chão");
            Assert.IsTrue(room.Blocks(11, 7), "um canto de água");
            Assert.IsFalse(room.Blocks(9, 7), "longe da água e do penhasco");
            Assert.IsTrue(room.Blocks(9, 10), "a porta continua bloqueando");
        }

        // Nenhuma peça junta água e penhasco: o tile que toca a água precisa dos quatro cantos de chão no terreno.
        [Test]
        public void WaterTouchingTheCliff_IsRefused()
        {
            var error = Assert.Throws<FormatException>(() => RoomLayout.Parse(WithCorners(FloorRoom(), WithCorner(PlateauCorners, 7, 4, '~'))), "água no canto ao lado da parede");
            StringAssert.Contains("linha 3, coluna 6", error.Message, "a recusa aponta o tile");
            Assert.DoesNotThrow(() => RoomLayout.Parse(WithCorners(FloorRoom(), WithCorner(PlateauCorners, 8, 4, '~'))), "com um canto de chão entre os dois, a sala passa");
        }

        // A lista dos adereços vem depois da grade dos cantos e de uma linha em branco (design, seção 8).
        static string WithList(string[] cornerRows, params string[] list) => WithCorners(FloorRoom(), cornerRows) + "\n\n" + string.Join("\n", list);

        static readonly string[] FlatCorners = Enumerable.Repeat(new string('.', RoomLayout.CornerWidth), RoomLayout.CornerHeight).ToArray();

        [Test]
        public void ReadsThePropListInPixels()
        {
            var room = RoomLayout.Parse(WithList(FlatCorners,
                "World1/Animated/willow 92 78",
                "World2/Props/stones 50 112 espelhado",
                "World2/RaijinArena/scorch_0 132 84 chão",
                "World1/FujinArena/ribbon 59 62 espelhado acima"));
            Assert.AreEqual(4, room.Props.Count, "uma linha por adereço");
            var willow = room.Props[0];
            Assert.AreEqual("World1/Animated/willow", willow.Art);
            Assert.AreEqual(92, willow.X);
            Assert.AreEqual(78, willow.Y);
            Assert.IsFalse(willow.Mirrored);
            Assert.AreEqual(PropLayer.Standing, willow.Layer, "sem palavra, o adereço fica de pé, com colisor");
            Assert.IsTrue(room.Props[1].Mirrored, "'espelhado' vira a imagem");
            Assert.AreEqual(PropLayer.Ground, room.Props[2].Layer, "'chão' é marca no chão");
            Assert.IsTrue(room.Props[3].Mirrored);
            Assert.AreEqual(PropLayer.Over, room.Props[3].Layer, "'acima' é desenhado por cima de outro adereço");
        }

        // A ponte e as pedras de travessia do Mundo 3: sem colisor, e a água debaixo delas deixa passar.
        [Test]
        public void PassageWord_MakesACrossing()
        {
            var room = RoomLayout.Parse(WithList(FlatCorners, "World3/Props/bridge 240 142 passagem", "World3/Props/stepping_stones 80 128 espelhado passagem"));
            Assert.AreEqual(PropLayer.Crossing, room.Props[0].Layer, "'passagem' é um adereço por onde se atravessa a água");
            Assert.IsTrue(room.Props[1].Mirrored, "'passagem' combina com 'espelhado'");
            Assert.AreEqual(PropLayer.Crossing, room.Props[1].Layer, "'passagem' depois de 'espelhado' também vale");
        }

        // A margem molhada (MU-06): por cima da água e da parede, sem colisor, e sem abrir a água como a passagem.
        [Test]
        public void OverlayWord_MakesAnOverlay()
        {
            var room = RoomLayout.Parse(WithList(FlatCorners, "World2/Overlays/wet_stones 0 0 sobre", "World3/Overlays/wet_stones 0 0 espelhado sobre"));
            Assert.AreEqual(PropLayer.Overlay, room.Props[0].Layer, "'sobre' é desenho por cima da água e da parede");
            Assert.IsTrue(room.Props[1].Mirrored, "'sobre' combina com 'espelhado'");
            Assert.AreEqual(PropLayer.Overlay, room.Props[1].Layer, "'sobre' depois de 'espelhado' também vale");
        }

        [Test]
        public void PropOutsideTheRoom_IsRefused()
        {
            Assert.Throws<FormatException>(() => RoomLayout.Parse(WithList(FlatCorners, "World2/Props/grass 330 40")), "x além dos 320 px");
            Assert.Throws<FormatException>(() => RoomLayout.Parse(WithList(FlatCorners, "World2/Props/grass 40 180")), "y além dos 176 px");
            Assert.Throws<FormatException>(() => RoomLayout.Parse(WithList(FlatCorners, "World2/Props/grass 40")), "sem o y");
        }

        [Test]
        public void UnknownWordInAPropLine_IsRefused()
        {
            var error = Assert.Throws<FormatException>(() => RoomLayout.Parse(WithList(FlatCorners, "World2/Props/grass 40 40", "World2/Props/stones 60 60 espelhad")), "palavra errada");
            StringAssert.Contains("espelhad", error.Message, "a recusa mostra a palavra");
            StringAssert.Contains("linha 2", error.Message, "e a linha da lista");
        }

        [Test]
        public void RoomWithoutList_HasNoProps()
        {
            var room = RoomLayout.Parse(WithCorners(FloorRoom(), FlatCorners));
            Assert.AreEqual(0, room.Props.Count, "as salas de hoje montam como antes");
            Assert.IsNull(room.Tileset, "e com o terreno e a água do mundo");
        }

        // O Grid fica meio tile abaixo da sala: o pixel (0, 0), canto de cima à esquerda, é (-10; 5,5).
        [Test]
        public void PixelBecomesRoomPosition()
        {
            var willow = RoomLayout.PixelToRoom(92, 78);
            Assert.AreEqual(-4.25f, willow.x, 1e-5f, "x = px/16 - 10");
            Assert.AreEqual(0.625f, willow.y, 1e-5f, "y = 5,5 - py/16");
            var corner = RoomLayout.PixelToRoom(0, 0);
            Assert.AreEqual(-10f, corner.x, 1e-5f);
            Assert.AreEqual(5.5f, corner.y, 1e-5f);
        }

        // A caixa do colisor de um adereço, na sala, marca os tiles que ela toca para o caminho dos inimigos.
        [Test]
        public void TilesUnderABox()
        {
            var pillar = RoomLayout.TilesUnder(-4.75f, 0.625f, -3.75f, 1.125f).ToList();
            CollectionAssert.AreEquivalent(new[] { (5, 4), (6, 4) }, pillar, "a caixa cruza a divisa das colunas 5 e 6, dentro da linha 4");
            var exact = RoomLayout.TilesUnder(-10f, 4.5f, -9f, 5.5f).ToList();
            CollectionAssert.AreEquivalent(new[] { (0, 0) }, exact, "só encostar na divisa não marca o vizinho");
        }

        // A Arena do Fujin tem um tileset só, o das nuvens: '~' é a nuvem e '.' é o palco, sem penhasco.
        [Test]
        public void ReadsTheRoomTileset()
        {
            var room = RoomLayout.Parse(WithList(FlatCorners, "terreno World1/FujinArena/Clouds", "World1/Props/pillar 88 84"));
            Assert.AreEqual("World1/FujinArena/Clouds", room.Tileset);
            Assert.AreEqual(1, room.Props.Count, "a linha do terreno não é adereço");
            var error = Assert.Throws<FormatException>(() => RoomLayout.Parse(WithList(PlateauCorners, "terreno World1/FujinArena/Clouds")), "planalto com um tileset só");
            StringAssert.Contains("terreno", error.Message);
        }

        // A margem do final (SF-03) fica fora dos mundos: sem a linha da água, o rio sairia com o lago do Mundo 1.
        [Test]
        public void WaterLine_NamesTheWaterTileset()
        {
            var room = RoomLayout.Parse(WithList(FlatCorners, "penhasco World3/Terrain", "água World3/Water"));
            Assert.AreEqual("World3/Water", room.WaterTileset, "a linha \"água <pasta>\" escolhe a água da sala");
        }

        // As salas dos mundos não têm a linha e continuam com a água do mundo que as lista.
        [Test]
        public void WithoutWaterLine_WaterTilesetIsNull()
        {
            var room = RoomLayout.Parse(WithList(FlatCorners, "penhasco World3/Terrain"));
            Assert.IsNull(room.WaterTileset, "sem a linha, o montador usa a água do mundo");
        }

        // O caminho de pedra do santuário (SA-01): ':' nos cantos, com o tileset dele na lista.
        static readonly string[] PathLines = { "penhasco SafeRoom/Courtyard", "caminho SafeRoom/Path" };

        // O tile que toca um canto de caminho e tem os quatro cantos de chão sai do tileset do caminho; sem isso o
        // pátio sairia só de cascalho.
        [Test]
        public void TileTouchingThePath_ComesFromThePath()
        {
            var room = RoomLayout.Parse(WithList(WithCorner(FlatCorners, 10, 5, ':'), PathLines));
            foreach (var (column, row) in new[] { (9, 4), (10, 4), (9, 5), (10, 5) })
                Assert.IsTrue(room.PathTile(column, row), $"o tile ({column}, {row}) toca o canto de caminho");
            Assert.AreEqual(RoomLayout.Ground, room.Terrain(10, 5), "o caminho é chão");
            Assert.IsFalse(room.Blocks(10, 5), "e não bloqueia o andar nem o caminho dos inimigos");
        }

        // Nenhuma peça junta caminho e penhasco: o tile que toca os dois fica com a peça do penhasco, como o do pé
        // do altar no pátio aprovado.
        [Test]
        public void TileTouchingPathAndCliff_KeepsTheCliff()
        {
            var room = RoomLayout.Parse(WithList(WithCorner(PlateauCorners, 5, 5, ':'), PathLines));
            Assert.IsFalse(room.PathTile(5, 4), "o tile entre a parede (linha 4 dos cantos) e o caminho fica com o penhasco");
        }

        [Test]
        public void TileWithoutPath_IsNotPath()
        {
            var room = RoomLayout.Parse(WithList(WithCorner(FlatCorners, 10, 5, ':'), PathLines));
            Assert.IsFalse(room.PathTile(2, 2), "longe do caminho, o tile é do cascalho");
        }

        // A entrada do pátio fica em cima do caminho, pelo torii.
        [Test]
        public void DoorOnThePath_IsAccepted()
        {
            var tiles = FloorRoom();
            tiles[5][0] = 'E';
            var corners = WithCorner(WithCorner(WithCorner(WithCorner(FlatCorners, 0, 5, ':'), 1, 5, ':'), 0, 6, ':'), 1, 6, ':');
            var room = RoomLayout.Parse(WithCorners(tiles, corners) + "\n\n" + string.Join("\n", PathLines));
            Assert.IsTrue(room.Entrance.HasValue, "a porta com os quatro cantos de caminho é aceita");
        }

        // O santuário não é de mundo nenhum: a lista diz os tilesets dele.
        [Test]
        public void ReadsTheCliffAndPathTilesets()
        {
            var room = RoomLayout.Parse(WithList(FlatCorners, "penhasco SafeRoom/Courtyard", "caminho SafeRoom/Path", "SafeRoom/Props/torii 2 118"));
            Assert.AreEqual("SafeRoom/Courtyard", room.CliffTileset);
            Assert.AreEqual("SafeRoom/Path", room.PathTileset);
            Assert.AreEqual(1, room.Props.Count, "as duas linhas não são adereços");
        }

        // Sem o tileset do caminho, o ':' sairia com uma peça qualquer.
        [Test]
        public void PathWithoutPathTileset_IsRefused()
        {
            var error = Assert.Throws<FormatException>(() => RoomLayout.Parse(WithList(WithCorner(FlatCorners, 10, 5, ':'), "penhasco SafeRoom/Courtyard")), "':' sem a linha caminho");
            StringAssert.Contains("caminho", error.Message, "a recusa diz o que falta");
            Assert.Throws<FormatException>(() => RoomLayout.Parse(WithCorners(FloorRoom(), WithCorner(FlatCorners, 10, 5, ':'))), "':' sem lista nenhuma");
        }

        // MU-09: o colisor do penhasco segue a beirada desenhada. Com o PlateauCorners, o planalto ocupa os cantos das
        // colunas 4 a 6 nas linhas 2 e 3, e a linha 4 debaixo dele vira penhasco.
        static RoomLayout Plateau() => RoomLayout.Parse(WithCorners(FloorRoom(), PlateauCorners));
        static (float, float, float, float) Part(float x, float y, float w, float h) => (x, y, w, h);

        [Test]
        public void GroundTile_HasNoRock()
        {
            CollectionAssert.IsEmpty(Plateau().RockParts(10, 6), "longe do planalto, o tile é todo chão");
        }

        // O achado do card: descendo até o planalto, a peça desenha o chão nas 12 a 13 linhas de cima.
        [Test]
        public void TileAboveThePlateau_BlocksOnlyTheBottomBand()
        {
            CollectionAssert.AreEqual(new[] { Part(0f, 0f, 1f, 0.25f) }, Plateau().RockParts(5, 1), "só a faixa de baixo é penhasco");
        }

        [Test]
        public void TileBelowTheCliff_BlocksAllButTheBottomBand()
        {
            CollectionAssert.AreEqual(new[] { Part(0f, 0.25f, 1f, 0.75f) }, Plateau().RockParts(5, 4), "o pé do penhasco deixa a faixa de baixo livre");
        }

        [Test]
        public void RockTile_BlocksWhole_AndOneCorner_BlocksItsQuarter()
        {
            CollectionAssert.AreEqual(new[] { Part(0f, 0f, 1f, 1f) }, Plateau().RockParts(5, 2), "todo de planalto, o tile inteiro");
            CollectionAssert.AreEqual(new[] { Part(0f, 0f, 0.5f, 0.25f) }, Plateau().RockParts(6, 1), "só o canto de baixo à esquerda é planalto: o quarto dele");
        }

        // A água desenha a margem no meio do tile: com os cantos de baixo na água, só a metade de baixo bloqueia.
        [Test]
        public void TileAboveTheWater_BlocksOnlyTheBottomHalf()
        {
            var lake = WithCorner(WithCorner(FlatCorners, 5, 2, '~'), 6, 2, '~');
            var room = RoomLayout.Parse(WithCorners(FloorRoom(), lake));
            CollectionAssert.AreEqual(new[] { Part(0f, 0f, 1f, 0.5f) }, room.WaterParts(5, 1), "a metade de cima é chão desenhado");
            CollectionAssert.IsEmpty(room.RockParts(5, 1), "água não é penhasco");
        }

        // Só o chão deixa passar: parede, água, portas e todo adereço (com colisor na layer Wall) bloqueiam.
        [Test]
        public void OnlyFloor_LetsEnemiesThrough()
        {
            foreach (TileKind kind in Enum.GetValues(typeof(TileKind)))
                Assert.AreEqual(kind != TileKind.Floor, RoomLayout.Blocks(kind), $"{kind} deveria {(kind == TileKind.Floor ? "deixar passar" : "bloquear")}");
        }
    }
}
