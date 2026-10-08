using System;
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

        // Só o chão deixa passar: parede, água, portas e todo adereço (com colisor na layer Wall) bloqueiam.
        [Test]
        public void OnlyFloor_LetsEnemiesThrough()
        {
            foreach (TileKind kind in Enum.GetValues(typeof(TileKind)))
                Assert.AreEqual(kind != TileKind.Floor, RoomLayout.Blocks(kind), $"{kind} deveria {(kind == TileKind.Floor ? "deixar passar" : "bloquear")}");
        }
    }
}
