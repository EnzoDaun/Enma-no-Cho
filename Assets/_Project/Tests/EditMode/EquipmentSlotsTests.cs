using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class EquipmentSlotsTests
    {
        // Dois espaços, como os do ninja (design, seção 4).
        static EquipmentSlots<string> Slots() => new EquipmentSlots<string>(2);

        [Test]
        public void First_GoesToFirstSlot()
        {
            var slots = Slots();
            slots.Put("Bandana");
            Assert.AreEqual("Bandana", slots[0], "o primeiro item vai para o primeiro quadrinho do HUD");
            Assert.IsNull(slots[1], "o segundo espaço continua vazio");
        }

        [Test]
        public void WithFreeSlot_NothingIsLeftOnTheGround()
        {
            var slots = Slots();
            Assert.IsNull(slots.Put("Bandana"), "com espaço livre, nada fica no chão");
            Assert.IsNull(slots.Put("Tabi"), "o segundo ainda cabe sem tirar ninguém");
        }

        [Test]
        public void Second_GoesToSecondSlot_KeepingTheFirst()
        {
            var slots = Slots();
            slots.Put("Bandana");
            slots.Put("Tabi");
            Assert.AreEqual("Bandana", slots[0], "o primeiro continua onde estava");
            Assert.AreEqual("Tabi", slots[1], "o segundo vai para o espaço livre");
        }

        [Test]
        public void Third_TakesTheOldestPlace_AndReturnsIt()
        {
            var slots = Slots();
            slots.Put("Bandana");
            slots.Put("Tabi");
            Assert.AreEqual("Bandana", slots.Put("Máscara"), "com os dois cheios, sai o mais antigo, para ficar no chão");
            Assert.AreEqual("Máscara", slots[0], "o novo entra no lugar do que saiu: o quadrinho não troca de posição");
            Assert.AreEqual("Tabi", slots[1], "o outro fica onde estava");
        }

        [Test]
        public void Fourth_TakesThePlaceOfTheOneThatIsNowOldest()
        {
            var slots = Slots();
            slots.Put("Bandana");
            slots.Put("Tabi");
            slots.Put("Máscara");
            Assert.AreEqual("Tabi", slots.Put("Contas"), "a idade conta de quando o item entrou, e não da posição");
            Assert.AreEqual("Máscara", slots[0], "a máscara, mais nova, fica");
            Assert.AreEqual("Contas", slots[1], "as Contas entram no lugar do Tabi");
        }
    }
}
