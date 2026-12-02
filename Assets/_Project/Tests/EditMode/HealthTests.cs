using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class HealthTests
    {
        [Test]
        public void TakeDamage_ReducesCurrentByAmount()
        {
            var health = new Health(5);

            health.TakeDamage(2, now: 0f);

            Assert.AreEqual(3, health.Current, "dano de 2 em vida 5 deveria deixar 3");
        }

        [Test]
        public void TakeDamage_NeverGoesBelowZero()
        {
            var health = new Health(3);

            health.TakeDamage(5, now: 0f);

            Assert.AreEqual(0, health.Current, "dano maior que a vida deveria parar em 0");
            Assert.IsTrue(health.IsDead, "vida 0 deveria contar como morto");
        }

        [Test]
        public void Died_FiresOnlyOnce_EvenWithDamageAfterDeath()
        {
            var health = new Health(2);
            var deaths = 0;
            health.Died += () => deaths++;

            health.TakeDamage(2, now: 0f);
            health.TakeDamage(1, now: 5f);

            Assert.AreEqual(1, deaths, "o evento de morte deveria disparar uma única vez");
        }

        [Test]
        public void TakeDamage_DuringInvulnerability_IsIgnored()
        {
            var health = new Health(5, invulnerabilityDuration: 1f);

            health.TakeDamage(1, now: 0f);
            health.TakeDamage(1, now: 0.5f);

            Assert.AreEqual(4, health.Current, "o segundo golpe caiu dentro da invulnerabilidade e deveria ser ignorado");
        }

        [Test]
        public void TakeDamage_AfterInvulnerabilityEnds_CountsAgain()
        {
            var health = new Health(5, invulnerabilityDuration: 1f);

            health.TakeDamage(1, now: 0f);
            health.TakeDamage(1, now: 1f);

            Assert.AreEqual(3, health.Current, "no instante em que a invulnerabilidade acaba, o dano volta a contar");
        }

        [Test]
        public void Heal_RecoversHealth()
        {
            var health = new Health(5);
            health.TakeDamage(3, now: 0f);

            health.Heal(1);

            Assert.AreEqual(3, health.Current, "cura de 1 em vida 2 deveria deixar 3");
        }

        [Test]
        public void Heal_NeverExceedsMax()
        {
            var health = new Health(5);
            health.TakeDamage(2, now: 0f);

            health.Heal(10);

            Assert.AreEqual(5, health.Current, "a cura deveria parar na vida máxima");
        }

        // A regra do máximo (combinada com o Enzo): o equipável muda só o máximo; o amuleto enche o que somou.
        [Test]
        public void SetMax_Raising_DoesNotFill()
        {
            var health = new Health(5);
            health.TakeDamage(2, now: 0f);

            health.SetMax(6);

            Assert.AreEqual(6, health.Max, "o equipável de vida sobe o máximo");
            Assert.AreEqual(3, health.Current, "pôr um equipável não cura");
        }

        [Test]
        public void SetMax_Lowering_CutsWhatIsOver()
        {
            var full = new Health(6);
            full.SetMax(5);
            Assert.AreEqual(5, full.Max);
            Assert.AreEqual(5, full.Current, "com a vida cheia, tirar o equipável corta o coração que sobra");

            var hurt = new Health(6);
            hurt.TakeDamage(3, now: 0f);
            hurt.SetMax(5);
            Assert.AreEqual(3, hurt.Current, "abaixo do novo máximo, a vida fica como está");
        }

        [Test]
        public void AddToMax_FillsWhatItAdds()
        {
            var health = new Health(5);
            health.TakeDamage(2, now: 0f);

            health.AddToMax(1);

            Assert.AreEqual(6, health.Max);
            Assert.AreEqual(4, health.Current, "o amuleto de vida chega com o coração cheio");
        }
    }
}
