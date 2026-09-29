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
    }
}
