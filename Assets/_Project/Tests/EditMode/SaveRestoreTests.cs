using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class SaveRestoreTests
    {
        [Test]
        public void PowerBook_SavesLearnedPowersByName()
        {
            var book = new PowerBook();
            book.Learn(PowerLesson.Futon);
            CollectionAssert.AreEqual(new[] { "Futon" }, book.SavedPowers(), "o Fūton aprendido vai ao save pelo nome");
        }

        [Test]
        public void PowerBook_RestoresPowersAndAttack()
        {
            var book = new PowerBook();
            book.Restore(new[] { "Futon", "Raiton" }, "Raiton");
            Assert.IsTrue(book.FutonKnown && book.RaitonKnown, "os dois poderes salvos voltam aprendidos");
            Assert.AreEqual(AttackPower.Raiton, book.Attack, "o Raiton volta no botão direito");
        }

        [Test]
        public void PowerBook_RestoreKeepsShurikenWithoutRaiton()
        {
            var book = new PowerBook();
            book.Restore(new[] { "Futon" }, "Raiton");
            Assert.AreEqual(AttackPower.Shuriken, book.Attack, "sem o Raiton aprendido, o ataque salvo não vale");
        }

        [Test]
        public void Forge_RestoresSavedLevel()
        {
            var forge = new ForgeLevels<string>(10, 1, 2);
            forge.Restore("Katana", 2);
            Assert.AreEqual(2, forge.Level("Katana"), "a katana volta no nível 2 do ferreiro");
            Assert.AreEqual(7, forge.Damage("Katana", 5), "e com o dano do nível");
        }

        [Test]
        public void Forge_RestoreStopsAtMax()
        {
            var forge = new ForgeLevels<string>(10, 1, 2);
            forge.Restore("Katana", 9);
            Assert.AreEqual(2, forge.Level("Katana"), "o nível salvo não passa do máximo do ferreiro");
        }

        [Test]
        public void World1_NoGuardianDefeated()
        {
            Assert.AreEqual((false, false), WorldProgress.DefeatedBefore(1), "no Mundo 1 nenhum chefe caiu");
        }

        [Test]
        public void World2_FujinDefeated()
        {
            Assert.AreEqual((true, false), WorldProgress.DefeatedBefore(2), "quem chega ao Mundo 2 venceu o Fujin");
        }

        [Test]
        public void World3_FujinAndRaijinDefeated()
        {
            Assert.AreEqual((true, true), WorldProgress.DefeatedBefore(3), "quem chega ao Mundo 3 venceu os dois");
        }

        [Test]
        public void SavedEquipment_FirstSlotLeavesOnNextSwap()
        {
            // O save não guarda qual entrou primeiro: pôr na ordem dos espaços faz o do primeiro sair na troca seguinte.
            var slots = new EquipmentSlots<string>(2);
            slots.Put("Bandana");
            slots.Put("Tabi");
            Assert.AreEqual("Bandana", slots.Put("OniMask"), "na troca depois de continuar, sai o do primeiro espaço");
            Assert.AreEqual("OniMask", slots[0]);
            Assert.AreEqual("Tabi", slots[1]);
        }
    }
}
