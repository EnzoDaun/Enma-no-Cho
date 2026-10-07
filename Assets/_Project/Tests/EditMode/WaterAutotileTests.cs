using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class WaterAutotileTests
    {
        // A vizinhança em texto, linha 0 em cima: '~' é água, qualquer outro caractere é seco.
        // A peça pedida é sempre a do meio da grade.
        static string PieceOf(params string[] rows)
        {
            Func<int, int, bool> isWater = (c, r) => r >= 0 && r < rows.Length && c >= 0 && c < rows[r].Length && rows[r][c] == '~';
            return WaterAutotile.Piece(isWater, rows[0].Length / 2, rows.Length / 2);
        }

        [Test]
        public void MiddleOfALake_UsesTheMiddlePiece()
        {
            Assert.AreEqual("c14_r7", PieceOf("~~~", "~~~", "~~~"), "água nos 4 lados e nas 4 diagonais é o meio do lago");
        }

        [Test]
        public void SideOfALake_UsesItsOwnSidePiece()
        {
            Assert.AreEqual("c14_r6", PieceOf("...", "~~~", "~~~"), "seco em cima é a margem de cima");
            Assert.AreEqual("c14_r8", PieceOf("~~~", "~~~", "..."), "seco embaixo é a margem de baixo");
            Assert.AreEqual("c13_r7", PieceOf(".~~", ".~~", ".~~"), "seco à esquerda é a margem esquerda");
            Assert.AreEqual("c15_r7", PieceOf("~~.", "~~.", "~~."), "seco à direita é a margem direita");
        }

        [Test]
        public void CornerOfALake_UsesItsOwnCornerPiece()
        {
            Assert.AreEqual("c13_r6", PieceOf("...", ".~~", ".~~"), "água a leste, ao sul e na diagonal entre eles é o canto de cima à esquerda");
            Assert.AreEqual("c15_r6", PieceOf("...", "~~.", "~~."), "água a oeste, ao sul e na diagonal é o canto de cima à direita");
            Assert.AreEqual("c13_r8", PieceOf(".~~", ".~~", "..."), "água a leste, ao norte e na diagonal é o canto de baixo à esquerda");
            Assert.AreEqual("c15_r8", PieceOf("~~.", "~~.", "..."), "água a oeste, ao norte e na diagonal é o canto de baixo à direita");
        }

        [Test]
        public void BendOfAChannel_UsesTheCurvePiece()
        {
            Assert.AreEqual("c17_r6", PieceOf("...", ".~~", ".~."), "água a leste e ao sul com a diagonal seca é a curva de canal de cima à esquerda");
            Assert.AreEqual("c20_r6", PieceOf("...", "~~.", ".~."), "água a oeste e ao sul com a diagonal seca é a curva de cima à direita");
            Assert.AreEqual("c17_r9", PieceOf(".~.", ".~~", "..."), "água a leste e ao norte com a diagonal seca é a curva de baixo à esquerda");
            Assert.AreEqual("c20_r9", PieceOf(".~.", "~~.", "..."), "água a oeste e ao norte com a diagonal seca é a curva de baixo à direita");
        }

        [Test]
        public void StraightChannelAndItsEnds_UseTheCapsulePieces()
        {
            Assert.AreEqual("c16_r7", PieceOf(".~.", ".~.", ".~."), "canal vertical de 1 tile");
            Assert.AreEqual("c14_r9", PieceOf("...", "~~~", "..."), "canal horizontal de 1 tile");
            Assert.AreEqual("c16_r6", PieceOf("...", ".~.", ".~."), "água só embaixo é a ponta de cima do canal vertical");
            Assert.AreEqual("c16_r8", PieceOf(".~.", ".~.", "..."), "água só em cima é a ponta de baixo do canal vertical");
            Assert.AreEqual("c13_r9", PieceOf("...", ".~~", "..."), "água só à direita é a ponta esquerda do canal horizontal");
            Assert.AreEqual("c15_r9", PieceOf("...", "~~.", "..."), "água só à esquerda é a ponta direita do canal horizontal");
        }

        [Test]
        public void ShapesWithoutAPieceInTheSheet_AreRefusedWithTheCell()
        {
            var isolated = Assert.Throws<FormatException>(() => PieceOf("...", ".~.", "..."), "água isolada deveria ser recusada: c16_r9 é buraco de terra");
            StringAssert.Contains("coluna 1, linha 1", isolated.Message, "a mensagem deveria dizer a célula");

            var concave = Assert.Throws<FormatException>(() => PieceOf(".~~", "~~~", "~~~"), "canto côncavo deveria ser recusado: a folha não tem canto interno");
            StringAssert.Contains("coluna 1, linha 1", concave.Message, "a mensagem deveria dizer a célula");

            var concaveSide = Assert.Throws<FormatException>(() => PieceOf("...", "~~~", ".~~"), "lado de lago com a diagonal de dentro seca deveria ser recusado");
            StringAssert.Contains("coluna 1, linha 1", concaveSide.Message, "a mensagem deveria dizer a célula");
        }
    }
}
