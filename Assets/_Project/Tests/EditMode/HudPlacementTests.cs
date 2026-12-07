using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    // O lugar do ícone do E e da comparação da arma perto do HUD (NI-08). Coordenadas do Canvas, com o y para cima:
    // o HUD fica no alto, e descer é diminuir o y.
    public class HudPlacementTests
    {
        const float Margin = 4f;
        // Os corações, de x 4 a 124 e de y -20 a -4, e a linha das moedas, de y -50 a -40.
        static readonly HudBox Hearts = new HudBox(4f, -20f, 120f, 16f);
        static readonly HudBox Coins = new HudBox(4f, -50f, 60f, 10f);

        [Test]
        public void AboveIsClear_StaysAbove()
        {
            var above = new HudBox(150f, -80f, 40f, 12f);
            var beside = new HudBox(170f, -95f, 40f, 12f);
            var placed = HudPlacement.Place(above, beside, new[] { Hearts, Coins }, Margin);
            Assert.AreEqual((150f, -80f), (placed.X, placed.Y));
        }

        [Test]
        public void AboveTouchesTheHud_GoesBeside()
        {
            var above = new HudBox(20f, -24f, 40f, 12f);
            var beside = new HudBox(80f, -70f, 40f, 12f);
            var placed = HudPlacement.Place(above, beside, new[] { Hearts, Coins }, Margin);
            Assert.AreEqual((80f, -70f), (placed.X, placed.Y));
        }

        [Test]
        public void BesideTouchesAPart_GoesDownBelowIt()
        {
            var above = new HudBox(20f, -24f, 40f, 12f);
            // Do lado, de y -48 a -36: encosta nas moedas (de -50 a -40) e desce até o topo ficar em -54.
            var beside = new HudBox(30f, -48f, 40f, 12f);
            var placed = HudPlacement.Place(above, beside, new[] { Hearts, Coins }, Margin);
            Assert.AreEqual((30f, -66f), (placed.X, placed.Y));
        }

        [Test]
        public void TwoStackedParts_GoesBelowBothWhateverTheOrder()
        {
            var above = new HudBox(20f, -10f, 40f, 12f);
            // Do lado, de y -24 a -4: encosta nos corações; descendo deles, de -44 a -24, cai nas moedas, que vêm
            // antes na lista, e desce de novo até o topo ficar em -54.
            var beside = new HudBox(30f, -24f, 40f, 20f);
            var placed = HudPlacement.Place(above, beside, new[] { Coins, Hearts }, Margin);
            Assert.AreEqual((30f, -74f), (placed.X, placed.Y));
        }
    }
}
