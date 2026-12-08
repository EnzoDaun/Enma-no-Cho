using System;
using System.Linq;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    // A peça de cada tile pelos 4x4 cantos em volta dele (design, seções 7 e 8).
    public class CornerTilesetTests
    {
        // O nome da peça e o padrão 4x4 dos cantos, linha a linha: '.' é o 255 (qualquer canto). Os do penhasco
        // e da água foram copiados dos meta.json da arte própria (o penhasco é igual nos três mundos; a água dos
        // Mundos 1 e 3 também).
        static readonly string[,] CliffPieces =
        {
            { "t1_0_r1_c0", "..../.00./.00./...." },
            { "t1_1_r2_c1", "..../.00./.01./...." },
            { "t1_2_r2_c2", "..../.00./.11./...." },
            { "t1_3_r2_c3", "..../.00./.10./...." },
            { "t1_10_r3_c1", ".00./.01./.01./...." },
            { "t1_4_r4_c1", "..../.01./.01./...." },
            { "t1_5_r5_c2", "..../.11./.11./...." },
            { "t1_6_r3_c6", ".11./.10./.10./...." },
            { "t1_14_r4_c6", "..../.10./.10./...." },
            { "t1_8_r4_c3", "..../.10./.11./...." },
            { "t1_9_r4_c4", "..../.01./.11./...." },
            { "t1_16_r6_c4", "..../.11./.12./..0." },
            { "t1_17_r6_c5", "..../.11./.22./.00." },
            { "t1_18_r6_c6", "..../.10./.20./.00." },
            { "t1_19_r7_c4", ".1../.12./.10./...." },
            { "t1_20_r7_c5", ".11./.22./.00./...." },
            { "t1_21_r7_c6", "..../.20./.00./...." },
            { "t1_22_r8_c1", "..../.01./.02./.00." },
            { "t1_23_r8_c2", "..../.11./.21./.0.." },
            { "t1_24_r8_c4", "..../.10./.21./.01." },
            { "t1_25_r9_c1", "..../.02./.00./...." },
            { "t1_26_r9_c2", "..1./.21./.01./...." },
            { "t1_27_r9_c4", ".10./.21./.01./...." },
            { "t1_28_r10_c2", "..../.01./.12./.10." },
            { "t1_30_r11_c2", ".01./.12./.10./...." },
        };

        // Na água, o lower (0) é a água e o upper (1), a margem de calçamento.
        static readonly string[,] WaterPieces =
        {
            { "wang_13", "..../.11./.01./...." },
            { "wang_10", "..../.10./.10./...." },
            { "wang_4", "..../.01./.00./...." },
            { "wang_12", "..../.11./.00./...." },
            { "wang_6", "..../.01./.10./...." },
            { "wang_8", "..../.10./.00./...." },
            { "wang_0", "..../.00./.00./...." },
            { "wang_1", "..../.00./.01./...." },
            { "wang_11", "..../.10./.11./...." },
            { "wang_3", "..../.00./.11./...." },
            { "wang_2", "..../.00./.10./...." },
            { "wang_5", "..../.01./.01./...." },
            { "wang_15", "..../.11./.11./...." },
            { "wang_14", "..../.11./.10./...." },
            { "wang_9", "..../.10./.01./...." },
            { "wang_7", "..../.01./.11./...." },
        };

        static CornerTileset Tileset(string[,] pieces) => new CornerTileset(Enumerable.Range(0, pieces.GetLength(0))
            .Select(k => pieces[k, 1].Where(c => c != '/').Select(c => c == '.' ? CornerTileset.Any : c - '0').ToArray())
            .ToList());

        // Uma sala de chão com a grade dos cantos dada.
        static RoomLayout Room(params string[] corners)
        {
            var tiles = Enumerable.Repeat(new string('.', RoomLayout.Width), RoomLayout.Height);
            return RoomLayout.Parse(string.Join("\n", tiles) + "\n\n" + string.Join("\n", corners));
        }

        static string Cliff(RoomLayout room, int column, int row) => CliffPieces[Tileset(CliffPieces).Piece(room.Terrain, column, row), 0];

        static string WaterPiece(RoomLayout room, int column, int row) =>
            WaterPieces[Tileset(WaterPieces).Piece((x, y) => room.Water(x, y) ? 0 : 1, column, row), 0];

        static void PickEveryCliff(RoomLayout room)
        {
            var tileset = Tileset(CliffPieces);
            for (int row = 0; row < RoomLayout.Height; row++)
                for (int column = 0; column < RoomLayout.Width; column++)
                    tileset.Piece(room.Terrain, column, row);
        }

        [Test]
        public void ThePatternThatMatchesMostValues_IsChosen()
        {
            // Um tileset montado aqui: o chão comum, o chão com planalto em cima e o planalto inteiro.
            var tileset = Tileset(new[,]
            {
                { "chão", "..../.00./.00./...." },
                { "chão sob o planalto", ".11./.00./.00./...." },
                { "planalto", "..../.11./.11./...." },
            });
            int Pick(int above, int nw, int ne, int sw, int se) =>
                tileset.Piece((x, y) => y < 5 ? above : y == 5 ? (x == 5 ? nw : ne) : (x == 5 ? sw : se), 5, 5);

            Assert.AreEqual(0, Pick(0, 0, 0, 0, 0), "só o chão comum casa");
            Assert.AreEqual(1, Pick(1, 0, 0, 0, 0), "os dois de chão casam, e ganha o que casa mais valores");
            Assert.AreEqual(2, Pick(1, 1, 1, 1, 1), "os cantos de fora valem 255 no planalto inteiro");
            var error = Assert.Throws<FormatException>(() => Pick(0, 0, 1, 0, 1), "nenhum padrão casa com meio planalto");
            StringAssert.Contains("linha 5, coluna 5", error.Message, "a recusa aponta o tile");
        }

        // O planalto encostado no alto da tela continua além dela: o canto de fora repete o da borda, e a borda
        // esquerda do planalto não vira a peça do canto de cima.
        [Test]
        public void CornersOutsideTheRoom_RepeatTheBorder()
        {
            var room = Room(Enumerable.Range(0, RoomLayout.CornerHeight).Select(_ => "....^^^^^^...........").ToArray());
            Assert.AreEqual("t1_4_r4_c1", Cliff(room, 3, 0), "a borda esquerda comum, no alto da tela");
        }

        // O planalto nos cantos das colunas 4 a 9 e das linhas 2 a 5; a parede fica nos cantos da linha 6.
        static readonly string[] PlateauRoom =
        {
            ".....................",
            ".....................",
            "....^^^^^^...........",
            "....^^^^^^...........",
            "....^^^^^^...........",
            "....^^^^^^...........",
            ".....................",
            ".....................",
            ".....................",
            ".....................",
            ".....................",
            ".....................",
        };

        [Test]
        public void Plateau_GetsTheRightPieceAtEachPlace()
        {
            var room = Room(PlateauRoom);
            Assert.DoesNotThrow(() => PickEveryCliff(room), "um planalto retangular tem peça em todo tile");
            Assert.AreEqual("t1_0_r1_c0", Cliff(room, 6, 0), "longe do planalto, chão");
            Assert.AreEqual("t1_1_r2_c1", Cliff(room, 3, 1), "canto de cima à esquerda");
            Assert.AreEqual("t1_2_r2_c2", Cliff(room, 6, 1), "borda de cima");
            Assert.AreEqual("t1_3_r2_c3", Cliff(room, 9, 1), "canto de cima à direita");
            Assert.AreEqual("t1_10_r3_c1", Cliff(room, 3, 2), "borda esquerda logo abaixo do canto: a variante com chão em cima");
            Assert.AreEqual("t1_4_r4_c1", Cliff(room, 3, 3), "borda esquerda");
            Assert.AreEqual("t1_5_r5_c2", Cliff(room, 6, 3), "meio do planalto");
            Assert.AreEqual("t1_14_r4_c6", Cliff(room, 9, 3), "borda direita");
            Assert.AreEqual("t1_5_r5_c2", Cliff(room, 6, 4), "a última linha de grama ainda é planalto inteiro");
            Assert.AreEqual("t1_17_r6_c5", Cliff(room, 6, 5), "1ª linha da parede: a borda da grama e o alto da rocha");
            Assert.AreEqual("t1_20_r7_c5", Cliff(room, 6, 6), "2ª linha da parede: a rocha chega ao chão");
            Assert.AreEqual("t1_0_r1_c0", Cliff(room, 6, 7), "abaixo da parede, chão");
            Assert.AreEqual("t1_22_r8_c1", Cliff(room, 3, 5), "a quina de baixo à esquerda, na 1ª linha da parede");
            Assert.AreEqual("t1_25_r9_c1", Cliff(room, 3, 6), "a quina de baixo à esquerda, na 2ª linha");
            Assert.AreEqual("t1_18_r6_c6", Cliff(room, 9, 5), "a quina de baixo à direita, na 1ª linha da parede");
            Assert.AreEqual("t1_21_r7_c6", Cliff(room, 9, 6), "a quina de baixo à direita, na 2ª linha");
        }

        // Medido na sala de teste do Mundo 2 (design, seção 8): com uma linha só de diferença entre as bordas de
        // baixo de dois penhascos vizinhos, o tileset não tem a peça do canto.
        [Test]
        public void NeighbourCliffsOneRowApart_AreRefused_TwoRowsApartFit()
        {
            string[] Corners(int bottomOfTheRight)
            {
                var rows = Enumerable.Repeat(".....................", RoomLayout.CornerHeight).ToArray();
                for (int y = 2; y <= 5; y++)
                    rows[y] = "....^^^^^............";
                for (int y = 2; y <= bottomOfTheRight; y++)
                    rows[y] = rows[y].Substring(0, 8) + "^^^^^" + rows[y].Substring(13);
                return rows;
            }

            var error = Assert.Throws<FormatException>(() => PickEveryCliff(Room(Corners(6))), "bordas a uma linha de distância");
            StringAssert.Contains("linha 6, coluna 7", error.Message, "a recusa aponta o tile sem peça");
            var twoRows = Room(Corners(7));
            Assert.DoesNotThrow(() => PickEveryCliff(twoRows), "com duas linhas de diferença, todo tile tem peça");
            Assert.AreEqual("t1_23_r8_c2", Cliff(twoRows, 7, 5), "a parede da esquerda encosta no planalto mais baixo");
            Assert.AreEqual("t1_26_r9_c2", Cliff(twoRows, 7, 6), "e desce até o chão ao lado dele");
        }

        // O tileset de 16 peças tem todas as combinações: qualquer forma de lago, inclusive o canto côncavo.
        [Test]
        public void Lake_OfAnyShape_GetsItsWaterPieces()
        {
            var room = Room(
                ".....................",
                ".....................",
                ".....................",
                ".....................",
                ".....~~..............",
                ".....~~..............",
                ".....~~~~~...........",
                ".....~~~~~...........",
                ".....................",
                ".....................",
                ".....................",
                ".....................");
            Assert.AreEqual("wang_14", WaterPiece(room, 4, 3), "canto de cima à esquerda: água só no canto de baixo à direita");
            Assert.AreEqual("wang_0", WaterPiece(room, 5, 5), "meio do lago: água inteira");
            Assert.AreEqual("wang_4", WaterPiece(room, 6, 5), "o canto côncavo, onde o lago dobra");
            Assert.AreEqual("wang_12", WaterPiece(room, 8, 5), "borda de cima do braço da direita");
            Assert.AreEqual("wang_7", WaterPiece(room, 9, 7), "canto de baixo à direita");
        }
    }
}
