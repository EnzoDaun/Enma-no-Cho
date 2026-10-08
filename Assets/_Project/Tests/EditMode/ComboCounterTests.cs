using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class ComboCounterTests
    {
        [Test]
        public void ConsecutiveHits_AdvanceOneTwoThree()
        {
            var combo = new ComboCounter(maxSteps: 3, window: 0.5f);

            var steps = new[] { combo.Advance(0f), combo.Advance(0.2f), combo.Advance(0.4f) };

            CollectionAssert.AreEqual(new[] { 1, 2, 3 }, steps, "golpes dentro da janela deveriam avançar 1, 2, 3");
        }

        [Test]
        public void AfterThirdHit_WrapsBackToOne()
        {
            var combo = new ComboCounter(maxSteps: 3, window: 0.5f);
            combo.Advance(0f);
            combo.Advance(0.2f);
            combo.Advance(0.4f);

            Assert.AreEqual(1, combo.Advance(0.6f), "depois do 3º golpe o combo deveria voltar ao 1");
        }

        [Test]
        public void WindowExpired_ResetsToOne()
        {
            var combo = new ComboCounter(maxSteps: 3, window: 0.5f);
            combo.Advance(0f);
            combo.Advance(0.2f);

            Assert.AreEqual(1, combo.Advance(0.8f), "passados 0,6 s sem atacar, o combo deveria voltar ao 1");
        }
        // A lança tem 2 golpes e o sai tem 4 (design, seção 4): o combo volta ao 1 depois do último de cada arma.
        [Test]
        public void TwoStepCombo_WrapsAfterTheSecondHit()
        {
            var combo = new ComboCounter(maxSteps: 2, window: 0.5f);
            var steps = new[] { combo.Advance(0f), combo.Advance(0.2f), combo.Advance(0.4f) };
            CollectionAssert.AreEqual(new[] { 1, 2, 1 }, steps, "com 2 golpes, o 3º toque deveria voltar ao 1");
        }

        [Test]
        public void FourStepCombo_WrapsAfterTheFourthHit()
        {
            var combo = new ComboCounter(maxSteps: 4, window: 0.5f);
            var steps = new[] { combo.Advance(0f), combo.Advance(0.2f), combo.Advance(0.4f), combo.Advance(0.6f), combo.Advance(0.8f) };
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 1 }, steps, "com 4 golpes, o 5º toque deveria voltar ao 1");
        }

        // A lança tem recarga igual à janela (0,5 e 0,5): contada do golpe anterior, a janela fechava junto com a
        // recarga, e o 2º golpe nunca saía (design, seção 5).
        [Test]
        public void HitRightWhenTheCooldownEnds_ContinuesTheCombo()
        {
            var combo = new ComboCounter(maxSteps: 3, window: 0.5f, cooldown: 0.5f);
            combo.Advance(0f);
            Assert.AreEqual(2, combo.Advance(0.51f), "o golpe dado assim que a recarga acaba deveria ser o 2º");
        }

        [Test]
        public void PastTheCooldownPlusTheWindow_ResetsToOne()
        {
            var combo = new ComboCounter(maxSteps: 3, window: 0.5f, cooldown: 0.5f);
            combo.Advance(0f);
            Assert.AreEqual(1, combo.Advance(1.01f), "passadas a recarga e a janela, o combo deveria voltar ao 1");
        }
    }
}
