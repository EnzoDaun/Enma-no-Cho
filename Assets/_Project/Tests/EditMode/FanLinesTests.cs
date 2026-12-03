using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class FanLinesTests
    {
        const float Tolerance = 0.0001f;

        static float AngleOf((float x, float y) v) => (float)(Math.Atan2(v.y, v.x) * 180.0 / Math.PI);

        [Test]
        public void ReturnsOneLinePerCount()
        {
            Assert.AreEqual(5, FanLines.Directions(1f, 0f, 5, 20f).Length, "o leque de fogo do Oni deveria ter 5 linhas");
            Assert.AreEqual(3, FanLines.Directions(1f, 0f, 3, 20f).Length, "as lâminas do Fujin deveriam ter 3 linhas");
        }

        [Test]
        public void MiddleLine_IsTheAim()
        {
            var lines = FanLines.Directions(3f, 4f, 5, 20f);

            Assert.AreEqual(0.6f, lines[2].x, Tolerance, "a linha do meio deveria apontar para a mira (x)");
            Assert.AreEqual(0.8f, lines[2].y, Tolerance, "a linha do meio deveria apontar para a mira (y)");
        }

        [Test]
        public void AllLines_AreUnitLength()
        {
            foreach (var line in FanLines.Directions(3f, 4f, 5, 20f))
                Assert.AreEqual(1f, (float)Math.Sqrt(line.x * line.x + line.y * line.y), Tolerance, "toda linha deveria ter comprimento 1, senão o tiro dela sairia mais rápido");
        }

        [Test]
        public void NeighbourLines_AreSpacingApart()
        {
            var lines = FanLines.Directions(0f, -1f, 5, 20f);

            for (int i = 1; i < lines.Length; i++)
            {
                float between = Math.Abs(Math.Abs(AngleOf(lines[i]) - AngleOf(lines[i - 1])) % 360f);
                Assert.AreEqual(20f, between, Tolerance, $"as linhas {i - 1} e {i} deveriam ficar a 20° uma da outra");
            }
        }

        [Test]
        public void Lines_GoCounterclockwise_AroundTheAim()
        {
            var lines = FanLines.Directions(1f, 0f, 5, 20f);

            Assert.AreEqual(-40f, AngleOf(lines[0]), Tolerance, "com a mira à direita, a primeira linha deveria ficar a -40°");
            Assert.AreEqual(40f, AngleOf(lines[4]), Tolerance, "com a mira à direita, a última linha deveria ficar a +40°");
        }

        [Test]
        public void ZeroAim_FansAroundDown()
        {
            var lines = FanLines.Directions(0f, 0f, 3, 20f);

            Assert.AreEqual(0f, lines[1].x, Tolerance, "sem mira, a linha do meio deveria apontar para baixo (x)");
            Assert.AreEqual(-1f, lines[1].y, Tolerance, "sem mira, a linha do meio deveria apontar para baixo (y)");
            Assert.AreEqual(-110f, AngleOf(lines[0]), Tolerance, "sem mira, o leque deveria abrir em volta de baixo");
        }
    }
}
