using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    // O mestre do santuário (SA-06): ensina o poder do guardião vencido, um por conversa, e troca o do botão direito.
    public class PowerBookTests
    {
        [Test]
        public void NoGuardianDefeated_NothingToTeach()
        {
            Assert.AreEqual(PowerLesson.None, new PowerBook().NextLesson(false, false));
        }

        [Test]
        public void FujinDefeated_TeachesFuton()
        {
            Assert.AreEqual(PowerLesson.Futon, new PowerBook().NextLesson(true, false));
        }

        [Test]
        public void BothDefeatedAndNothingLearned_TeachesFutonFirst()
        {
            Assert.AreEqual(PowerLesson.Futon, new PowerBook().NextLesson(true, true));
        }

        [Test]
        public void FutonLearnedAndRaijinDefeated_TeachesRaiton()
        {
            var book = new PowerBook();
            book.Learn(PowerLesson.Futon);
            Assert.AreEqual(PowerLesson.Raiton, book.NextLesson(true, true));
        }

        [Test]
        public void WithoutRaiton_ChoosingItIsRefused()
        {
            var book = new PowerBook();
            Assert.IsFalse(book.TryChoose(AttackPower.Raiton));
            Assert.AreEqual(AttackPower.Shuriken, book.Attack);
        }

        [Test]
        public void WithRaiton_ChoosingSwapsBothWays()
        {
            var book = new PowerBook();
            book.Learn(PowerLesson.Raiton);
            Assert.IsTrue(book.TryChoose(AttackPower.Raiton));
            Assert.AreEqual(AttackPower.Raiton, book.Attack, "o Raiton deveria ir para o botão direito");
            Assert.IsTrue(book.TryChoose(AttackPower.Shuriken));
            Assert.AreEqual(AttackPower.Shuriken, book.Attack, "o shuriken deveria voltar");
        }
    }
}
