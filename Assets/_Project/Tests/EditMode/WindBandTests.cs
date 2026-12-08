using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class WindBandTests
    {
        const float Tolerance = 0.0001f;

        // Do (1, 1) para a direita, 6 de comprimento e 3 de largura: x de 1 a 7, y de -0,5 a 2,5.
        static WindBand ToTheRight() => new WindBand(1f, 1f, 2f, 0f, 6f, 3f);

        [Test]
        public void PointInTheMiddle_IsInside()
        {
            Assert.IsTrue(ToTheRight().Contains(4f, 1.5f), "o ninja no meio da faixa deveria ser empurrado");
        }

        [Test]
        public void PointBesideTheBand_IsOutside()
        {
            Assert.IsFalse(ToTheRight().Contains(4f, 2.6f), "o ninja ao lado da faixa não deveria ser empurrado");
            Assert.IsFalse(ToTheRight().Contains(4f, -0.6f), "o ninja do outro lado da faixa não deveria ser empurrado");
        }

        [Test]
        public void PointBehindTheOrigin_IsOutside()
        {
            Assert.IsFalse(ToTheRight().Contains(0.9f, 1f), "o vento não deveria pegar o ninja atrás do Fujin");
        }

        [Test]
        public void PointPastTheEnd_IsOutside()
        {
            Assert.IsFalse(ToTheRight().Contains(7.1f, 1f), "a faixa deveria acabar na parede");
        }

        [Test]
        public void DiagonalBand_PointInTheMiddle_IsInside()
        {
            // Para cima e à direita, a 45°: o ponto (2, 2) está a 2,83 do começo, no eixo da faixa.
            var band = new WindBand(0f, 0f, 1f, 1f, 5f, 1f);

            Assert.IsTrue(band.Contains(2f, 2f), "a faixa na diagonal deveria pegar o ponto no eixo dela");
            Assert.IsFalse(band.Contains(2f, 0f), "a faixa na diagonal não deveria pegar o ponto fora dela");
        }

        [Test]
        public void Corners_AreHalfTheWidthToEachSide()
        {
            var corners = ToTheRight().Corners();

            Assert.AreEqual(4, corners.Length, "o contorno da faixa deveria ter 4 cantos");
            Assert.AreEqual(1f, corners[0].x, Tolerance, "o 1º canto deveria ficar no começo da faixa");
            Assert.AreEqual(2.5f, corners[0].y, Tolerance, "o 1º canto deveria ficar a meia largura, à esquerda do vento");
            Assert.AreEqual(7f, corners[1].x, Tolerance, "o 2º canto deveria ficar no fim da faixa");
            Assert.AreEqual(2.5f, corners[1].y, Tolerance, "o 2º canto deveria ficar a meia largura, à esquerda do vento");
            Assert.AreEqual(7f, corners[2].x, Tolerance, "o 3º canto deveria ficar no fim da faixa");
            Assert.AreEqual(-0.5f, corners[2].y, Tolerance, "o 3º canto deveria ficar a meia largura, à direita do vento");
            Assert.AreEqual(1f, corners[3].x, Tolerance, "o 4º canto deveria ficar no começo da faixa");
            Assert.AreEqual(-0.5f, corners[3].y, Tolerance, "o 4º canto deveria ficar a meia largura, à direita do vento");
        }
    }
}
