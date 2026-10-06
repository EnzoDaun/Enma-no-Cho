using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class TypewriterTests
    {
        [Test]
        public void StartsWithNoVisibleLetter()
        {
            var typewriter = new Typewriter("Você caiu", charactersPerSecond: 10f);

            Assert.AreEqual(0, typewriter.VisibleCount, "a fala deveria começar sem nenhuma letra visível");
        }

        [Test]
        public void ShowsMoreLettersOverTime_AtConfiguredRate()
        {
            var typewriter = new Typewriter("Você caiu", charactersPerSecond: 10f);

            typewriter.Advance(0.25f);
            Assert.AreEqual(2, typewriter.VisibleCount, "a 10 letras/s, 0,25 s deveria mostrar 2 letras");
            Assert.AreEqual("Vo", typewriter.Visible, "deveriam aparecer as 2 primeiras letras");

            typewriter.Advance(0.25f);
            Assert.AreEqual(5, typewriter.VisibleCount, "o tempo deveria se acumular: 0,5 s no total mostra 5 letras");
        }

        [Test]
        public void Complete_ShowsWholeTextAtOnce()
        {
            var typewriter = new Typewriter("Você caiu", charactersPerSecond: 10f);
            typewriter.Advance(0.1f);

            typewriter.Complete();

            Assert.AreEqual("Você caiu", typewriter.Visible, "completar deveria mostrar o texto inteiro na hora");
            Assert.IsTrue(typewriter.IsFinished, "depois de completar a fala deveria estar terminada");
        }

        [Test]
        public void FinishesOnlyWithWholeTextVisible()
        {
            var typewriter = new Typewriter("Você caiu", charactersPerSecond: 10f);

            typewriter.Advance(0.5f);
            Assert.IsFalse(typewriter.IsFinished, "com 5 de 9 letras a fala não deveria estar terminada");

            typewriter.Advance(10f);
            Assert.IsTrue(typewriter.IsFinished, "passado tempo de sobra a fala deveria estar terminada");
            Assert.AreEqual(9, typewriter.VisibleCount, "nunca deveria mostrar mais letras do que o texto tem");
        }

        [Test]
        public void AdvanceAfterComplete_KeepsWholeText()
        {
            var typewriter = new Typewriter("Você caiu", charactersPerSecond: 10f);
            typewriter.Advance(0.1f);
            typewriter.Complete();

            typewriter.Advance(0.016f);

            Assert.AreEqual(9, typewriter.VisibleCount, "o quadro seguinte ao clique não pode esconder de novo o que já apareceu");
        }

        [Test]
        public void EmptyText_StartsFinished()
        {
            var typewriter = new Typewriter("", charactersPerSecond: 10f);

            Assert.IsTrue(typewriter.IsFinished, "uma fala vazia deveria nascer terminada");
        }
    }
}
