using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class CreditsScrollTests
    {
        // Tela de 176 px, texto de 100 px, subindo 20 px por segundo.
        static CreditsScroll Scroll() => new CreditsScroll(speed: 20f, textHeight: 100f, screenHeight: 176f);

        // Os créditos entram de fora da tela: no começo, o topo do texto está na borda de baixo.
        [Test]
        public void AtStart_TextTopIsAtTheBottomEdge()
        {
            Assert.AreEqual(0f, Scroll().Rise(0f), 1e-4f, "no começo o texto ainda não apareceu");
        }

        [Test]
        public void AfterSomeSeconds_RoseSpeedTimesTime()
        {
            Assert.AreEqual(50f, Scroll().Rise(2.5f), 1e-4f, "em 2,5 s a 20 px/s, o texto subiu 50 px");
        }

        // A volta ao menu não pode cortar a última linha: com ela ainda na tela, a rolagem continua.
        [Test]
        public void WhileLastLineIsOnScreen_IsNotDone()
        {
            Assert.IsFalse(Scroll().Done(13f), "em 13 s o texto subiu 260 px, e a última linha ainda está na tela (falta chegar a 276)");
        }

        [Test]
        public void WhenLastLineLeavesTheTop_IsDone()
        {
            Assert.IsTrue(Scroll().Done(13.8f), "em 13,8 s o texto subiu 276 px: a última linha passou da borda de cima");
        }
    }
}
