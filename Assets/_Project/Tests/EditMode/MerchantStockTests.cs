using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class MerchantStockTests
    {
        [Test]
        public void World1_SellsNothing()
        {
            Assert.AreEqual(MerchantItem.None, MerchantStock.For(1, false, false), "antes do Fujin o tanuki não vende");
        }

        [Test]
        public void World2_SellsPrayerBeads()
        {
            Assert.AreEqual(MerchantItem.PrayerBeads, MerchantStock.For(2, false, false), "depois do Fujin, as Contas");
        }

        [Test]
        public void World2_WithBeads_SellsNothing()
        {
            Assert.AreEqual(MerchantItem.None, MerchantStock.For(2, true, false), "quem já tem as Contas não compra outra");
        }

        [Test]
        public void World3_WithoutBeads_SellsBeads()
        {
            Assert.AreEqual(MerchantItem.PrayerBeads, MerchantStock.For(3, false, false), "faltam as duas: as Contas primeiro");
        }

        [Test]
        public void World3_WithBeads_SellsMask()
        {
            Assert.AreEqual(MerchantItem.OniMask, MerchantStock.For(3, true, false), "com as Contas, falta a Máscara");
        }

        [Test]
        public void World3_WithBoth_SellsNothing()
        {
            Assert.AreEqual(MerchantItem.None, MerchantStock.For(3, true, true), "não falta nenhuma");
        }
    }
}
