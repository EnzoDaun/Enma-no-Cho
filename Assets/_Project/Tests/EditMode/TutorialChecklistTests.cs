using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class TutorialChecklistTests
    {
        // Mover, atacar e esquivar, na ordem do painel.
        const int Move = 0, Attack = 1, Dash = 2;

        static TutorialChecklist NewChecklist() => new TutorialChecklist(3);

        [Test]
        public void StartsWithEverythingPending()
        {
            var checklist = NewChecklist();
            Assert.IsFalse(checklist.IsDone(Move), "mover não deveria começar feito");
            Assert.IsFalse(checklist.IsDone(Attack), "atacar não deveria começar feito");
            Assert.IsFalse(checklist.IsDone(Dash), "esquivar não deveria começar feito");
            Assert.IsFalse(checklist.IsFinished, "a lista não deveria começar terminada");
        }

        [Test]
        public void DoingOneAction_MarksOnlyIt()
        {
            var checklist = NewChecklist();
            checklist.Mark(Move);
            Assert.IsTrue(checklist.IsDone(Move), "mover deveria ficar feito");
            Assert.IsFalse(checklist.IsDone(Attack), "andar não deveria marcar atacar");
            Assert.IsFalse(checklist.IsDone(Dash), "andar não deveria marcar esquivar");
        }

        [Test]
        public void RepeatingAnAction_ChangesNothing()
        {
            var checklist = NewChecklist();
            checklist.Mark(Attack);
            checklist.Mark(Attack);
            Assert.IsTrue(checklist.IsDone(Attack), "atacar de novo não deveria desfazer a marca");
            Assert.IsFalse(checklist.IsDone(Move), "repetir o ataque não deveria marcar outra ação");
            Assert.IsFalse(checklist.IsFinished, "repetir uma ação não deveria contar como as outras");
        }

        [Test]
        public void FinishesOnlyWhenEveryActionIsDone()
        {
            var checklist = NewChecklist();
            checklist.Mark(Move);
            checklist.Mark(Attack);
            Assert.IsFalse(checklist.IsFinished, "com esquivar pendente a lista não deveria terminar");
            checklist.Mark(Dash);
            Assert.IsTrue(checklist.IsFinished, "com as três feitas a lista deveria terminar");
        }

        [Test]
        public void ForcedFinish_EndsEvenWithPendingActions()
        {
            var checklist = NewChecklist();
            checklist.Mark(Move);
            checklist.Finish();
            Assert.IsTrue(checklist.IsFinished, "com a sala limpa a lista deveria terminar mesmo com ações pendentes");
        }
    }
}
