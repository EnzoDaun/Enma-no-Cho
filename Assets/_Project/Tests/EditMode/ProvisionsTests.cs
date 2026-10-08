using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class ProvisionsTests
    {
        // Os valores iniciais da seção 5 do design: 2 onigiris, cada um cura 2, numa vida de 5.
        const int MaxHealth = 5;

        static Provisions NewProvisions() => new Provisions(2, 2);

        [Test]
        public void StartsWithTheMaximum()
        {
            Assert.AreEqual(2, NewProvisions().Count, "o ninja deveria começar com os 2 onigiris");
        }

        [Test]
        public void EatingWithMissingHealth_SpendsOneAndSaysHowMuchItHeals()
        {
            var provisions = NewProvisions();
            Assert.IsTrue(provisions.CanEat(3, MaxHealth), "com vida faltando deveria dar para comer");
            Assert.AreEqual(2, provisions.Eat(3, MaxHealth), "comer deveria dizer que cura 2");
            Assert.AreEqual(1, provisions.Count, "comer deveria gastar 1 onigiri");
        }

        [Test]
        public void FullHealth_DoesNotSpend()
        {
            var provisions = NewProvisions();
            Assert.IsFalse(provisions.CanEat(MaxHealth, MaxHealth), "com vida cheia não deveria dar para comer");
            Assert.AreEqual(0, provisions.Eat(MaxHealth, MaxHealth), "com vida cheia comer não deveria curar");
            Assert.AreEqual(2, provisions.Count, "com vida cheia o onigiri não deveria ser gasto");
        }

        [Test]
        public void NoOnigiri_RefusesWithoutChangingAnything()
        {
            var provisions = NewProvisions();
            provisions.Eat(1, MaxHealth);
            provisions.Eat(1, MaxHealth);
            Assert.AreEqual(0, provisions.Count, "depois de comer os dois não deveria sobrar onigiri");
            Assert.IsFalse(provisions.CanEat(1, MaxHealth), "sem onigiri não deveria dar para comer");
            Assert.AreEqual(0, provisions.Eat(1, MaxHealth), "sem onigiri comer não deveria curar");
            Assert.AreEqual(0, provisions.Count, "sem onigiri a conta não deveria mudar");
        }

        [Test]
        public void Refill_ReturnsToTheMaximum()
        {
            var provisions = NewProvisions();
            provisions.Eat(1, MaxHealth);
            Assert.AreEqual(1, provisions.Count, "comer um deveria deixar 1");
            provisions.Refill();
            Assert.AreEqual(2, provisions.Count, "reabastecer deveria voltar aos 2");
        }

        [Test]
        public void NeverAboveTheMaximumNorNegative()
        {
            var provisions = NewProvisions();
            provisions.Refill();
            provisions.Refill();
            Assert.AreEqual(2, provisions.Count, "reabastecer cheio não deveria passar do máximo");
            for (int i = 0; i < 3; i++)
                provisions.Eat(1, MaxHealth);
            Assert.AreEqual(0, provisions.Count, "comer mais vezes do que há onigiris não deveria ficar negativo");
        }
    }
}
