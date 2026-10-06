using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class TribunalLinesTests
    {
        static readonly string[] Opening = { "Você caiu em batalha, shinobi.", "Eu sou Enma.", "Vença o guardião do Sanzu." };
        static readonly string[] Rebirth = { "De volta, shinobi?", "O Sanzu ainda espera. Vá." };

        [Test]
        public void NoDeaths_ReturnsOpeningLines()
        {
            var lines = new TribunalLines(Opening, Rebirth);

            CollectionAssert.AreEqual(Opening, lines.For(deaths: 0), "na primeira vez Enma deveria dizer as falas de abertura");
        }

        [Test]
        public void OneDeath_ReturnsRebirthLines()
        {
            var lines = new TribunalLines(Opening, Rebirth);

            CollectionAssert.AreEqual(Rebirth, lines.For(deaths: 1), "depois de morrer uma vez Enma deveria dizer as falas de renascimento");
        }

        [Test]
        public void ManyDeaths_KeepReturningRebirthLines()
        {
            var lines = new TribunalLines(Opening, Rebirth);

            CollectionAssert.AreEqual(Rebirth, lines.For(deaths: 5), "as falas de abertura não deveriam voltar depois da primeira morte");
        }
    }
}
