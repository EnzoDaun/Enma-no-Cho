using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class StrikePatternTests
    {
        const float Tolerance = 0.0001f;

        static float Distance((float x, float y) a, (float x, float y) b) =>
            (float)Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));

        [Test]
        public void Marked_ReturnsOnePointPerCircle()
        {
            Assert.AreEqual(3, StrikePattern.Marked(2f, 1f, 3, 2.2f, 0f).Length, "os raios marcados deveriam ter 3 círculos");
            Assert.AreEqual(4, StrikePattern.Marked(2f, 1f, 4, 2.2f, 0f).Length, "na segunda fase deveriam ser 4 círculos");
        }

        [Test]
        public void Marked_FirstCircle_IsOnTheNinja()
        {
            var points = StrikePattern.Marked(2f, 1f, 3, 2.2f, 30f);

            Assert.AreEqual(2f, points[0].x, Tolerance, "o primeiro raio deveria cair em cima do ninja (x)");
            Assert.AreEqual(1f, points[0].y, Tolerance, "o primeiro raio deveria cair em cima do ninja (y)");
        }

        [Test]
        public void Marked_OthersAreAtTheDistance_SpreadEvenly()
        {
            var points = StrikePattern.Marked(2f, 1f, 4, 2.2f, 90f);

            for (int i = 1; i < points.Length; i++)
                Assert.AreEqual(2.2f, Distance(points[i], (2f, 1f)), Tolerance, $"o círculo {i} deveria ficar a 2,2 do ninja");
            // Três em volta, a 120° um do outro: a 90°, 210° e 330°.
            Assert.AreEqual(2f, points[1].x, Tolerance, "o 1º em volta deveria começar no ângulo pedido (x)");
            Assert.AreEqual(3.2f, points[1].y, Tolerance, "o 1º em volta deveria começar no ângulo pedido (y)");
            float side = 2.2f * (float)Math.Sqrt(3);
            Assert.AreEqual(side, Distance(points[1], points[2]), Tolerance, "os de volta deveriam ficar espalhados por igual");
            Assert.AreEqual(side, Distance(points[2], points[3]), Tolerance, "os de volta deveriam ficar espalhados por igual");
        }

        [Test]
        public void Line_ReturnsOnePointPerCircle()
        {
            Assert.AreEqual(6, StrikePattern.Line(0f, 0f, 6f, 0f, 6).Length, "a linha deveria ter 6 círculos");
        }

        [Test]
        public void Line_LastCircle_IsWhereTheNinjaWas()
        {
            var points = StrikePattern.Line(1f, 1f, 4f, 5f, 6);

            Assert.AreEqual(4f, points[5].x, Tolerance, "o último círculo deveria cair onde o ninja estava (x)");
            Assert.AreEqual(5f, points[5].y, Tolerance, "o último círculo deveria cair onde o ninja estava (y)");
        }

        [Test]
        public void Line_GoesFromTheRaijinToTheNinja_WithEqualSteps()
        {
            // Do (1, 1) ao (4, 5): 5 de distância, em 5 passos de 1, o primeiro já um passo à frente do Raijin.
            var points = StrikePattern.Line(1f, 1f, 4f, 5f, 5);

            Assert.AreEqual(1.6f, points[0].x, Tolerance, "o primeiro círculo deveria ficar um passo à frente do Raijin (x)");
            Assert.AreEqual(1.8f, points[0].y, Tolerance, "o primeiro círculo deveria ficar um passo à frente do Raijin (y)");
            for (int i = 1; i < points.Length; i++)
                Assert.AreEqual(1f, Distance(points[i], points[i - 1]), Tolerance, $"o passo até o círculo {i} deveria ser igual aos outros");
        }
    }
}
