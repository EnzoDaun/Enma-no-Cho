using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class BossPhaseTrackerTests
    {
        [Test]
        public void StartsInPhaseOne()
        {
            var tracker = new BossPhaseTracker(maxHealth: 40, phaseTwoThreshold: 0.5f);

            Assert.AreEqual(1, tracker.Phase, "o chefe deveria começar na fase 1");
        }

        [Test]
        public void EntersPhaseTwo_AtHalfHealthOrLess()
        {
            var tracker = new BossPhaseTracker(maxHealth: 40, phaseTwoThreshold: 0.5f);

            tracker.ReportHealth(21);
            Assert.AreEqual(1, tracker.Phase, "com 21 de 40 (acima de 50%) deveria continuar na fase 1");

            tracker.ReportHealth(20);
            Assert.AreEqual(2, tracker.Phase, "com 20 de 40 (exatamente 50%) deveria entrar na fase 2");
        }

        [Test]
        public void EnteredPhaseTwo_FiresOnlyOnce()
        {
            var tracker = new BossPhaseTracker(maxHealth: 40, phaseTwoThreshold: 0.5f);
            var changes = 0;
            tracker.EnteredPhaseTwo += () => changes++;

            tracker.ReportHealth(20);
            tracker.ReportHealth(10);
            tracker.ReportHealth(5);

            Assert.AreEqual(1, changes, "a troca de fase deveria disparar uma única vez");
        }
    }
}
