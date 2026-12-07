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

        // A regra do máximo (combinada com o Enzo): trocar a Contas de Oração no chão não pode encher o Ki.
        [Test]
        public void SwappingTheBeadsOnTheFloor_DoesNotRefill()
        {
            var ki = new KiMeter(4, 3);
            ki.TrySpend();
            ki.TrySpend();

            ki.SetMax(3);
            Assert.AreEqual(3, ki.Max, "sem as Contas, o máximo volta a 3");
            Assert.AreEqual(2, ki.Charges, "abaixo do novo máximo, as cargas ficam como estão");
            ki.SetMax(4);
            Assert.AreEqual(2, ki.Charges, "pôr as Contas de volta não enche");
        }

        [Test]
        public void SetMax_Lowering_CutsWhatIsOver()
        {
            var ki = new KiMeter(4, 3);
            ki.SetMax(3);
            Assert.AreEqual(3, ki.Charges, "com o Ki cheio, tirar as Contas corta a carga que sobra");
        }

        // O Raiton gasta 2 de uma vez (design, seção 5).
        [Test]
        public void SpendingTwo_WithTwoCharges_LeavesNone()
        {
            var ki = NewMeter();
            ki.TrySpend();
            Assert.IsTrue(ki.TrySpend(2), "com 2 cargas o Raiton deveria sair");
            Assert.AreEqual(0, ki.Charges);
        }

        [Test]
        public void SpendingTwo_WithOneCharge_RefusesAndKeepsIt()
        {
            var ki = NewMeter();
            ki.TrySpend();
            ki.TrySpend();
            Assert.IsFalse(ki.TrySpend(2), "com 1 carga o Raiton deveria ser recusado");
            Assert.AreEqual(1, ki.Charges, "a recusa não gasta a carga que sobrou");
        }

        [Test]
        public void AddToMax_FillsWhatItAdds()
        {
            var ki = NewMeter();
            ki.TrySpend();

            ki.AddToMax(1);

            Assert.AreEqual(4, ki.Max);
            Assert.AreEqual(3, ki.Charges, "o amuleto de Ki chega com a carga cheia");
        }
    }
}
