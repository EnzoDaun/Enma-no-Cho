using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class WindupCycleTests
    {
        // O brilho do atirador: 0,5 s de aviso e 1 s de recuperação antes do próximo tiro.
        static WindupCycle Shooter() => new WindupCycle(0.5f, 1f);

        [Test]
        public void StartsReady_AndTheWindupLastsItsTime()
        {
            var cycle = Shooter();
            Assert.IsFalse(cycle.Busy(0f), "sem aviso começado, o inimigo está livre");
            cycle.Begin(10f);
            Assert.IsTrue(cycle.InWindup(10f), "o aviso começa na hora");
            Assert.IsTrue(cycle.InWindup(10.49f), "e dura o tempo dele");
            Assert.IsTrue(cycle.Busy(10.2f), "durante o aviso, ocupado");
        }

        [Test]
        public void TheStrikeComesOnce_WhenTheWindupEnds()
        {
            var cycle = Shooter();
            cycle.Begin(0f);
            Assert.IsFalse(cycle.TryStrike(0.3f), "antes do fim do aviso, o golpe não sai");
            Assert.IsTrue(cycle.TryStrike(0.5f), "no fim do aviso, sai");
            Assert.IsFalse(cycle.TryStrike(0.6f), "e não repete: senão o tiro sairia duas vezes");
            Assert.IsFalse(cycle.InWindup(0.6f), "o aviso acabou");
        }

        // A janela para o ninja atacar (design, seção 6): nada de aviso novo até a recuperação acabar.
        [Test]
        public void AfterTheStrike_TheRecoveryHoldsTheNextWindup()
        {
            var cycle = Shooter();
            cycle.Begin(0f);
            cycle.TryStrike(0.5f);
            Assert.IsTrue(cycle.Busy(1.4f), "na recuperação, ocupado");
            cycle.Begin(1.4f);
            Assert.IsFalse(cycle.InWindup(1.4f), "começar outro aviso na recuperação é ignorado");
            Assert.IsFalse(cycle.Busy(1.5f), "a recuperação conta do golpe: 0,5 + 1");
            cycle.Begin(1.5f);
            Assert.IsTrue(cycle.InWindup(1.5f), "acabada a recuperação, o aviso começa de novo");
        }

        // O tanque: 0,8 s de aviso, 1 s de janela depois do golpe, e golpeia quem estiver a até 1,4.
        static WindupCycle Tank() => new WindupCycle(0.8f, 1f);
        const float TankReach = 1.4f;

        [Test]
        public void OutOfReach_TheWindupDoesNotStart()
        {
            var cycle = Tank();
            Assert.IsFalse(cycle.TryBegin(0f, 3f, TankReach), "longe, o tanque não golpeia: continua andando");
            Assert.IsFalse(cycle.InWindup(0f), "e não fica parado em aviso");
        }

        [Test]
        public void InReachAndFree_TheWindupStarts_ButNotWhileBusy()
        {
            var cycle = Tank();
            Assert.IsTrue(cycle.TryBegin(0f, 1f, TankReach), "perto e livre, o aviso começa");
            Assert.IsFalse(cycle.TryBegin(0.4f, 1f, TankReach), "no meio do aviso, não recomeça");
            cycle.TryStrike(0.8f);
            Assert.IsFalse(cycle.TryBegin(1.5f, 1f, TankReach), "na janela do ninja depois do golpe, também não");
            Assert.IsTrue(cycle.TryBegin(1.9f, 1f, TankReach), "acabada a janela, golpeia de novo");
        }

        // O piscar é o aviso (design, seção 6): alterna no ritmo, aceso primeiro, e só enquanto o aviso dura.
        [Test]
        public void TheBlinkAlternates_OnlyDuringTheWindup()
        {
            var cycle = new WindupCycle(0.8f, 0f);
            Assert.IsFalse(cycle.Lit(0.05f, 0.1f), "antes do aviso, o corpo não pisca");
            cycle.Begin(0f);
            Assert.IsTrue(cycle.Lit(0.05f, 0.1f), "no primeiro intervalo, aceso");
            Assert.IsFalse(cycle.Lit(0.15f, 0.1f), "no segundo, apagado");
            Assert.IsTrue(cycle.Lit(0.25f, 0.1f), "no terceiro, aceso de novo");
            Assert.IsFalse(cycle.Lit(0.85f, 0.1f), "acabado o aviso, não pisca mais");
        }
    }
}
