using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class AttributesTests
    {
        // Os números da seção 5 do design.
        static Attributes Ninja() => new Attributes(health: 5, ki: 3, strength: 0, speed: 0);
        static readonly AttributeBonus Bandana = new AttributeBonus(strength: 1);
        static readonly AttributeBonus Tabi = new AttributeBonus(speed: 2);
        static readonly AttributeBonus OniMask = new AttributeBonus(strength: 2, speed: -1);
        static readonly AttributeBonus LifeAmulet = new AttributeBonus(health: 1);
        static readonly AttributeBonus KiAmulet = new AttributeBonus(ki: 1);

        static void AssertValues(Attributes attributes, int health, int ki, int strength, int speed, string because)
        {
            Assert.AreEqual(health, attributes.Health, "Vida: " + because);
            Assert.AreEqual(ki, attributes.Ki, "Ki: " + because);
            Assert.AreEqual(strength, attributes.Strength, "Força: " + because);
            Assert.AreEqual(speed, attributes.Speed, "Velocidade: " + because);
        }

        [Test]
        public void StartingValues_AreTheOnesGiven()
        {
            AssertValues(Ninja(), 5, 3, 0, 0, "sem item nenhum, valem os de partida");
        }

        [Test]
        public void EquippedItem_Adds_AndRemovedStopsAdding()
        {
            var ninja = Ninja();
            ninja.Equip(Bandana);
            AssertValues(ninja, 5, 3, 1, 0, "a Bandana soma 1 de Força");
            ninja.Unequip(Bandana);
            AssertValues(ninja, 5, 3, 0, 0, "tirada, ela deixa de somar");
        }

        [Test]
        public void RemovingOneItem_KeepsTheOther()
        {
            var ninja = Ninja();
            ninja.Equip(Bandana);
            ninja.Equip(Tabi);
            AssertValues(ninja, 5, 3, 1, 2, "os dois espaços somam juntos");
            ninja.Unequip(Bandana);
            AssertValues(ninja, 5, 3, 0, 2, "tirar a Bandana não tira o Tabi");
        }

        [Test]
        public void Amulet_AddsForever()
        {
            var ninja = Ninja();
            ninja.AddAmulet(LifeAmulet);
            ninja.AddAmulet(KiAmulet);
            AssertValues(ninja, 6, 4, 0, 0, "cada amuleto soma 1 ao atributo dele");
            Assert.Throws<InvalidOperationException>(() => ninja.Unequip(LifeAmulet), "amuleto não é equipável: não sai");
            AssertValues(ninja, 6, 4, 0, 0, "a recusa não muda nada");
        }

        [Test]
        public void OniMask_AddsStrength_AndTakesSpeed()
        {
            var ninja = Ninja();
            ninja.Equip(OniMask);
            AssertValues(ninja, 5, 3, 2, -1, "a máscara é a escolha arriscada: Força +2 e Velocidade -1");
        }
    }
}
