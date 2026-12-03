using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class WorldLayoutTests
    {
        // Sala 20x11 de chão com borda de parede e as portas pedidas, no texto que o RoomLayout lê.
        static RoomLayout Room(params (char kind, int column, int row)[] doors)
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
            foreach (var d in doors)
                rows[d.row][d.column] = d.kind;
            var lines = new string[rows.Length];
            for (int i = 0; i < rows.Length; i++)
                lines[i] = new string(rows[i]);
            return RoomLayout.Parse(string.Join("\n", lines));
        }

        [Test]
        public void NextRoom_TouchesTheSideOfThePreviousExit()
        {
            var first = Room(('E', 0, 5), ('S', 19, 5));
            var second = Room(('E', 0, 5));
            var places = WorldLayout.Place(new[] { first, second });
            Assert.AreEqual(0, places[0].X, "a primeira sala fica na origem");
            Assert.AreEqual(0, places[0].Y, "a primeira sala fica na origem");
            Assert.AreEqual(RoomLayout.Width, places[1].X, "saída à direita: a sala seguinte começa logo depois, 20 tiles à direita");
            Assert.AreEqual(0, places[1].Y, "portas na mesma linha: a sala seguinte fica na mesma altura");
        }

        [Test]
        public void Doors_LineUp()
        {
            // A curva do Mundo 1: saída em cima da Sala 1 (coluna 17), entrada embaixo da Sala 2 (coluna 9).
            var first = Room(('E', 0, 5), ('S', 17, 0));
            var second = Room(('E', 9, RoomLayout.Height - 1));
            var places = WorldLayout.Place(new[] { first, second });
            var exit = WorldLayout.DoorTile(places[0], first.Exit.Value);
            var entrance = WorldLayout.DoorTile(places[1], second.Entrance.Value);
            Assert.AreEqual(exit.X, entrance.X, "a entrada fica na mesma coluna da saída");
            Assert.AreEqual(exit.Y + 1, entrance.Y, "a entrada fica logo acima da saída");
        }

        // Saída de 2 tiles com entrada de 1 deixaria um tile da abertura dando para fora da sala seguinte.
        [Test]
        public void DoorsOfDifferentLengths_AreRefused()
        {
            var first = Room(('E', 0, 5), ('S', 19, 5), ('S', 19, 6));
            var second = Room(('E', 0, 5));
            var error = Assert.Throws<FormatException>(() => WorldLayout.Place(new[] { first, second }), "saída de 2 com entrada de 1");
            StringAssert.Contains("comprimento", error.Message, "a recusa diz por quê");
        }

        [Test]
        public void LongDoors_LineUpByTheFirstTile()
        {
            var first = Room(('E', 0, 5), ('S', 9, 0), ('S', 10, 0));
            var second = Room(('E', 9, RoomLayout.Height - 1), ('E', 10, RoomLayout.Height - 1));
            var places = WorldLayout.Place(new[] { first, second });
            var exit = WorldLayout.DoorTile(places[0], first.Exit.Value);
            var entrance = WorldLayout.DoorTile(places[1], second.Entrance.Value);
            Assert.AreEqual(exit.X, entrance.X, "o primeiro tile da entrada fica na coluna do primeiro tile da saída");
            Assert.AreEqual(exit.Y + 1, entrance.Y, "a entrada fica logo acima da saída");
        }

        [Test]
        public void ExitAndEntranceThatDoNotFaceEachOther_AreRefused()
        {
            var first = Room(('E', 0, 5), ('S', 19, 5));
            var second = Room(('E', 9, 0));
            Assert.Throws<FormatException>(() => WorldLayout.Place(new[] { first, second }), "saída à direita com entrada em cima deveria ser recusada");
        }

        [Test]
        public void TwoRoomsInTheSamePlace_AreRefused()
        {
            // Direita, cima, esquerda, baixo: a volta fecha e a quinta sala cai em cima da primeira.
            int bottom = RoomLayout.Height - 1;
            var first = Room(('E', 0, 5), ('S', 19, 5));
            var second = Room(('E', 0, 5), ('S', 9, 0));
            var third = Room(('E', 9, bottom), ('S', 0, 5));
            var fourth = Room(('E', 19, 5), ('S', 9, bottom));
            var fifth = Room(('E', 9, 0));
            Assert.Throws<FormatException>(() => WorldLayout.Place(new[] { first, second, third, fourth, fifth }), "a quinta sala cairia em cima da primeira e deveria ser recusada");
        }
    }
}
