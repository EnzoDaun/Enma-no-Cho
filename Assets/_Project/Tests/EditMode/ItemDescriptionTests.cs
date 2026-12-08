using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class ItemDescriptionTests
    {
        const string NonBreaking = "\u00A0";

        // Os casos de texto leem com espaço comum; o caso do espaço inseparável fica no fim, sozinho.
        static string Effect(AttributeBonus bonus) => ItemDescription.Effect(bonus).Replace(NonBreaking, " ");

        [Test]
        public void Bandana_SaysStrength()
        {
            Assert.AreEqual("Força +1", Effect(new AttributeBonus(strength: 1)),
                "a Bandana soma 1 de Força");
        }

        [Test]
        public void OniMask_ShowsTheNegative()
        {
            Assert.AreEqual("Força +2, Velocidade -1", Effect(new AttributeBonus(strength: 2, speed: -1)),
                "a máscara tira Velocidade, e o texto tem de mostrar o sinal de menos");
        }

        [Test]
        public void LifeAmulet_SaysMaxHealth()
        {
            Assert.AreEqual("Vida máxima +1", Effect(new AttributeBonus(health: 1)),
                "o amuleto de vida soma ao máximo, e não cura");
        }

        [Test]
        public void KiAmulet_SaysMaxKi()
        {
            Assert.AreEqual("Ki máximo +1", Effect(new AttributeBonus(ki: 1)),
                "o amuleto de Ki soma ao máximo de cargas");
        }

        [Test]
        public void AllFour_InTheOrderOfThePause()
        {
            Assert.AreEqual("Vida máxima +1, Ki máximo +1, Força +1, Velocidade +1",
                Effect(new AttributeBonus(1, 1, 1, 1)),
                "a ordem é a do painel do ninja na pausa: Vida, Ki, Força e Velocidade");
        }

        [Test]
        public void NoBonus_IsEmpty()
        {
            Assert.AreEqual("", Effect(new AttributeBonus()),
                "sem bônus não há o que dizer");
        }

        [Test]
        public void NameAndNumber_NeverSplitAcrossLines()
        {
            Assert.AreEqual("Velocidade" + NonBreaking + "-1", ItemDescription.Effect(new AttributeBonus(speed: -1)),
                "a linha da pausa quebra, e \"Velocidade\" numa linha com \"-1\" na outra não se lê");
        }
    }
}
