using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class CooldownTests
    {
        [Test]
        public void StartsReady()
        {
            var cooldown = new Cooldown(0.6f);

            Assert.IsTrue(cooldown.IsReady(now: 0f), "uma recarga nova deveria começar pronta");
        }

        [Test]
        public void AfterUse_IsNotReadyBeforeDuration()
        {
            var cooldown = new Cooldown(0.5f);

            cooldown.TryUse(now: 0f);

            Assert.IsFalse(cooldown.IsReady(now: 0.25f), "no meio da recarga não deveria estar pronta");
        }

        [Test]
        public void AfterUse_IsReadyExactlyWhenDurationCompletes()
        {
            var cooldown = new Cooldown(0.5f);

            cooldown.TryUse(now: 2f);

            Assert.IsTrue(cooldown.IsReady(now: 2.5f), "ao completar a duração exata deveria estar pronta");
        }

        [Test]
        public void UsingWhileNotReady_DoesNotRestartCountdown()
        {
            var cooldown = new Cooldown(1f);
            cooldown.TryUse(now: 0f);

            var usedAgain = cooldown.TryUse(now: 0.5f);

            Assert.IsFalse(usedAgain, "usar antes de ficar pronta deveria ser recusado");
            Assert.IsTrue(cooldown.IsReady(now: 1f), "a tentativa recusada não deveria ter reiniciado a contagem");
        }
    }
}
