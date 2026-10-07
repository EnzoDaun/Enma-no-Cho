using System;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class WalletTests
    {
        [Test]
        public void NewWallet_StartsEmpty()
        {
            Assert.AreEqual(0, new Wallet().Coins, "quem entra na partida não tem moeda nenhuma");
        }

        [Test]
        public void Adding_RaisesTheBalance()
        {
            var wallet = new Wallet();
            wallet.Add(1);
            wallet.Add(2);
            Assert.AreEqual(3, wallet.Coins, "pegar 1 moeda e depois 2 deveria dar 3");
        }

        [Test]
        public void SpendingWithEnough_LowersAndConfirms()
        {
            var wallet = new Wallet();
            wallet.Add(10);
            Assert.IsTrue(wallet.TrySpend(10), "com 10 moedas, gastar 10 deveria dar certo");
            Assert.AreEqual(0, wallet.Coins, "depois de gastar tudo deveria sobrar 0");
        }

        [Test]
        public void SpendingWithoutEnough_RefusesAndKeepsTheBalance()
        {
            var wallet = new Wallet();
            wallet.Add(5);
            Assert.IsFalse(wallet.TrySpend(10), "com 5 moedas, gastar 10 deveria ser recusado");
            Assert.AreEqual(5, wallet.Coins, "a compra recusada não pode cobrar pela metade");
        }

        [Test]
        public void NegativeAmount_IsAProgrammingError()
        {
            var wallet = new Wallet();
            wallet.Add(5);
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Add(-1), "somar valor negativo é erro de quem chamou");
            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.TrySpend(-1), "gastar valor negativo viraria moeda de graça");
            Assert.AreEqual(5, wallet.Coins, "o saldo não muda com a chamada errada");
        }
    }
}
