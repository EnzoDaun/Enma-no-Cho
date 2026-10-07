using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class KiMeterTests
    {
        // Os valores iniciais da seção 5 do design: 3 cargas, e cada 3 acertos de espada enchem 1.
        static KiMeter NewMeter() => new KiMeter(3, 3);

        [Test]
        public void StartsFull()
        {
            Assert.AreEqual(3, NewMeter().Charges, "o ninja deveria começar com as 3 cargas de Ki");
        }

        [Test]
        public void Spending_TakesOneCharge()
        {
            var ki = NewMeter();
            Assert.IsTrue(ki.TrySpend(), "com carga deveria dar para atirar");
            Assert.AreEqual(2, ki.Charges, "atirar deveria gastar 1 carga");
        }

        [Test]
        public void WithoutCharge_RefusesAndChangesNothing()
        {
            var ki = NewMeter();
            ki.TrySpend();
            ki.TrySpend();
            ki.TrySpend();
            Assert.IsFalse(ki.TrySpend(), "sem carga atirar deveria ser recusado, para o jogo avisar");
            Assert.AreEqual(0, ki.Charges, "sem carga a conta não deveria ficar negativa");
        }

        [Test]
        public void EveryThreeHits_FillOneCharge()
        {
            var ki = NewMeter();
            ki.TrySpend();
            ki.RegisterHit();
            ki.RegisterHit();
            Assert.AreEqual(2, ki.Charges, "2 acertos ainda não deveriam encher carga");
            ki.RegisterHit();
            Assert.AreEqual(3, ki.Charges, "o 3º acerto deveria encher 1 carga");
        }

        [Test]
        public void NeverAboveTheMaximum()
        {
            var ki = NewMeter();
            for (int i = 0; i < 9; i++)
                ki.RegisterHit();
            Assert.AreEqual(3, ki.Charges, "acertar com o Ki cheio não deveria passar das 3 cargas");
            ki.TrySpend();
            ki.RegisterHit();
            Assert.AreEqual(2, ki.Charges, "acertos dados com o Ki cheio não deveriam ficar guardados para a próxima carga");
        }
    }
}
