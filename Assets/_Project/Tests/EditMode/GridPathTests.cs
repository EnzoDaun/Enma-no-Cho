using System;
using System.Collections.Generic;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class GridPathTests
    {
        // Grade em texto, linha 0 em cima: '#' bloqueia, qualquer outro caractere é livre.
        static List<GridCell> PathIn(string[] rows, GridCell start, GridCell goal) =>
            GridPath.Find((c, r) => rows[r][c] == '#', rows[0].Length, rows.Length, start, goal);

        // O caminho só anda uma célula por passo, nunca entra em bloqueio e não corta quina na diagonal.
        static void AssertWalkable(string[] rows, List<GridCell> path)
        {
            for (int i = 0; i < path.Count; i++)
            {
                var p = path[i];
                Assert.AreNotEqual('#', rows[p.Row][p.Column], $"o caminho passou pela célula bloqueada {p}");
                if (i == 0)
                    continue;
                var q = path[i - 1];
                int dc = p.Column - q.Column, dr = p.Row - q.Row;
                Assert.IsTrue(Math.Abs(dc) <= 1 && Math.Abs(dr) <= 1 && (dc != 0 || dr != 0), $"de {q} para {p} não é um passo");
                if (dc != 0 && dr != 0)
                    Assert.IsTrue(rows[q.Row][p.Column] != '#' && rows[p.Row][q.Column] != '#', $"de {q} para {p} cortou a quina");
            }
        }

        [Test]
        public void NoObstacle_GoesStraight()
        {
            var rows = new[] { "....." };
            var path = PathIn(rows, new GridCell(0, 0), new GridCell(4, 0));
            CollectionAssert.AreEqual(new[] { new GridCell(0, 0), new GridCell(1, 0), new GridCell(2, 0), new GridCell(3, 0), new GridCell(4, 0) }, path,
                "sem obstáculo o caminho deveria ser a linha reta");
        }

        [Test]
        public void Pillar_IsWalkedAround()
        {
            var rows = new[] { ".....", "..#..", "....." };
            var path = PathIn(rows, new GridCell(0, 1), new GridCell(4, 1));
            AssertWalkable(rows, path);
            Assert.AreEqual(new GridCell(0, 1), path[0], "o caminho começa no monge");
            Assert.AreEqual(new GridCell(4, 1), path[path.Count - 1], "o caminho termina no ninja");
            Assert.AreEqual(5, path.Count, "o caminho mais curto em volta de um pilar tem 5 células");
        }

        [Test]
        public void LakeOfRoom2_IsWalkedAround()
        {
            // O texto da Sala 2 (Prefabs/Rooms/Room2.txt), com '~' e as portas trocados por '#'.
            var rows = new[]
            {
                "####################",
                "#..................#",
                "#..................#",
                "#.....########.....#",
                "#.....########.....#",
                "#.....########.....#",
                "#.....########.....#",
                "#.....########.....#",
                "#..................#",
                "#..................#",
                "####################",
            };
            var path = PathIn(rows, new GridCell(3, 5), new GridCell(16, 5));
            AssertWalkable(rows, path);
            Assert.AreEqual(new GridCell(16, 5), path[path.Count - 1], "o monge deveria chegar ao outro lado do lago");
        }

        [Test]
        public void Diagonal_DoesNotCutACorner()
        {
            var rows = new[] { ".#", ".." };
            var path = PathIn(rows, new GridCell(0, 0), new GridCell(1, 1));
            CollectionAssert.AreEqual(new[] { new GridCell(0, 0), new GridCell(0, 1), new GridCell(1, 1) }, path,
                "com a quina bloqueada, a diagonal deveria dar a volta pelos lados livres");
        }

        [Test]
        public void SurroundedGoal_GivesAnEmptyPath()
        {
            var rows = new[] { "..#..", ".#.#.", "..#.." };
            var path = PathIn(rows, new GridCell(0, 1), new GridCell(2, 1));
            Assert.IsEmpty(path, "destino cercado não tem caminho, e o monge espera em vez de quebrar o jogo");
        }

        [Test]
        public void StartEqualsGoal_GivesJustThatCell()
        {
            var path = PathIn(new[] { "..." }, new GridCell(1, 0), new GridCell(1, 0));
            CollectionAssert.AreEqual(new[] { new GridCell(1, 0) }, path, "já no destino, o caminho é só a célula");
        }

        [Test]
        public void BlockedStartOrGoal_UsesTheNearestFreeCell()
        {
            // Os pés de quem está encostado no pilar podem cair na célula dele.
            var rows = new[] { ".....", ".#..#", "....." };
            var path = PathIn(rows, new GridCell(1, 1), new GridCell(4, 1));
            AssertWalkable(rows, path);
            Assert.AreEqual(1, Distance(path[0], new GridCell(1, 1)), "o caminho deveria começar ao lado do pilar");
            Assert.AreEqual(1, Distance(path[path.Count - 1], new GridCell(4, 1)), "o caminho deveria terminar ao lado do destino bloqueado");
        }

        static int Distance(GridCell a, GridCell b) => Math.Max(Math.Abs(a.Column - b.Column), Math.Abs(a.Row - b.Row));
    }
}
