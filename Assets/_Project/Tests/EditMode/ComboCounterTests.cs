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
    }
}
