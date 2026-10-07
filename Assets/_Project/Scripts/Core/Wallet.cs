using System;

namespace Game.Core
{
    // As moedas do ninja (design, seção 4): caem dos inimigos e pagam o ferreiro. Morrer zera a carteira,
    // porque o Renascer recarrega a cena e cria outra (design, seção 3).
    public class Wallet
    {
        public int Coins { get; private set; }

        public void Add(int amount)
        {
            Check(amount);
            Coins += amount;
        }

        // Saldo curto é normal no jogo e só recusa; valor negativo é erro de quem chamou e lança.
        public bool TrySpend(int amount)
        {
            Check(amount);
            if (amount > Coins)
                return false;
            Coins -= amount;
            return true;
        }

        // Sem esta trava, gastar -10 somaria 10: moeda de graça.
        static void Check(int amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "a quantidade de moedas não pode ser negativa");
        }
    }
}
