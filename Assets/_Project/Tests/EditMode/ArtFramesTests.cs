using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class ArtFramesTests
    {
        [Test]
        public void Animation_DropsFrameNumber()
        {
            Assert.AreEqual("walk_down", ArtFrames.Animation("walk_down_03"),
                "o número do quadro não faz parte da animação: walk_down_03 é um quadro do walk_down");
        }

        [Test]
        public void Animation_WithoutDirection_DropsFrameNumber()
        {
            Assert.AreEqual("gust", ArtFrames.Animation("gust_08"),
                "os chefes não têm direção no nome: gust_08 é um quadro do gust");
        }

        [Test]
        public void Animation_SingleFrame_KeepsName()
        {
            Assert.AreEqual("idle_down", ArtFrames.Animation("idle_down"),
                "o quadro único não tem número e já é o nome da animação");
        }

        [Test]
        public void Animation_NameEndingInWord_KeepsName()
        {
            Assert.AreEqual("wind_blade_slash_sheet", ArtFrames.Animation("wind_blade_slash_sheet"),
                "só um sufixo de dois dígitos é número de quadro; o resto é nome");
        }

        [Test]
        public void BottomRow_FindsLowestOpaqueRow()
        {
            // 3x4, de baixo para cima como no Unity: a linha 0 vazia, o pé na linha 1.
            var alpha = new byte[]
            {
                0, 0, 0,
                0, 255, 0,
                255, 255, 255,
                0, 255, 0,
            };

            Assert.AreEqual(1, ArtFrames.BottomRow(alpha, 3),
                "os pés são a linha opaca mais baixa; a linha 0 está vazia");
        }

        [Test]
        public void BottomRow_CountsFaintPixels()
        {
            // 2x2: o único pixel, quase transparente, está na linha 0.
            var alpha = new byte[] { 0, 1, 0, 0 };

            Assert.AreEqual(0, ArtFrames.BottomRow(alpha, 2),
                "qualquer alfa acima de zero é desenho: um pixel quase transparente ainda aparece na tela");
        }

        // O colisor do adereço é uma caixa por trecho contínuo do pé: o torii ganha uma caixa por coluna, e o vão
        // entre elas fica livre para passar.
        [Test]
        public void FootRuns_SplitsTheFeetByTheGap()
        {
            // 6x3, de baixo para cima: a linha 0 vazia (folga), dois pés na linha 1 e a viga em cima.
            var alpha = new byte[]
            {
                0, 0, 0, 0, 0, 0,
                255, 255, 0, 0, 255, 0,
                255, 255, 255, 255, 255, 255,
            };
            CollectionAssert.AreEqual(new[] { (0, 1), (4, 4) }, ArtFrames.FootRuns(alpha, 6, 1),
                "uma linha de pé: dois trechos, colunas 0 a 1 e a coluna 4");
            CollectionAssert.AreEqual(new[] { (0, 5) }, ArtFrames.FootRuns(alpha, 6, 2),
                "com a viga dentro das linhas olhadas, vira um trecho só");
        }

        [Test]
        public void FootRuns_EmptyImage_HasNone()
        {
            CollectionAssert.IsEmpty(ArtFrames.FootRuns(new byte[] { 0, 0, 0, 0 }, 2, 4), "sem desenho, sem colisor");
        }

        [Test]
        public void BottomRow_EmptyImage_IsMinusOne()
        {
            Assert.AreEqual(-1, ArtFrames.BottomRow(new byte[] { 0, 0, 0, 0 }, 2),
                "sem desenho não há pés; o importador recusa em vez de pôr o pivô no chão da tela");
        }
    }
}
