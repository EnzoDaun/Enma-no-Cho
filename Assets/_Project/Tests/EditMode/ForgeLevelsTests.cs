using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    // O ferreiro do santuário com os números da seção 5 do design: 10 moedas, +1 de dano, até 2 níveis. As moedas
    // disputam com o mercador, por isso a forja recusada não pode gastar nada; e o nível é de cada arma.
    public class ForgeLevelsTests
    {
        static ForgeLevels<string> Forge() => new ForgeLevels<string>(cost: 10, damagePerLevel: 1, maxLevel: 2);

        static Wallet WalletWith(int coins)
        {
            var wallet = new Wallet();
            wallet.Add(coins);
            return wallet;
        }

        [Test]
        public void TenCoinsAtLevelZero_ForgesToOneAndSpendsThem()
        {
            var forge = Forge();
            var wallet = WalletWith(10);
            Assert.IsTrue(forge.TryForge("katana", wallet));
            Assert.AreEqual((1, 0), (forge.Level("katana"), wallet.Coins));
        }

        [Test]
        public void NineCoins_ChangeNothing()
        {
            var forge = Forge();
            var wallet = WalletWith(9);
            Assert.IsFalse(forge.TryForge("katana", wallet));
            Assert.AreEqual((0, 9), (forge.Level("katana"), wallet.Coins));
        }

        [Test]
        public void AtMaxLevel_NothingChangesEvenWithCoins()
        {
            var forge = Forge();
            var wallet = WalletWith(50);
            forge.TryForge("katana", wallet);
            forge.TryForge("katana", wallet);
            int level = forge.Level("katana"), coins = wallet.Coins;
            Assert.IsFalse(forge.TryForge("katana", wallet));
            Assert.AreEqual((level, coins), (forge.Level("katana"), wallet.Coins));
        }

        [Test]
        public void SecondForge_CostsTheSameTenCoins()
        {
            var forge = Forge();
            var wallet = WalletWith(35);
            forge.TryForge("katana", wallet);
            // Aqui a katana está no nível 1, com 25 moedas.
            Assert.IsTrue(forge.TryForge("katana", wallet));
            Assert.AreEqual((2, 15), (forge.Level("katana"), wallet.Coins));
        }

        [Test]
        public void ForgingOneWeapon_DoesNotRaiseAnother()
        {
            var forge = Forge();
            forge.TryForge("katana", WalletWith(10));
            Assert.AreEqual((1, 0), (forge.Level("katana"), forge.Level("lança")));
        }

        [Test]
        public void Damage_CountsTheForge()
        {
            var forge = Forge();
            var wallet = WalletWith(20);
            forge.TryForge("katana", wallet);
            forge.TryForge("katana", wallet);
            Assert.AreEqual(3, forge.Damage("katana", 1));
        }
    }
}
