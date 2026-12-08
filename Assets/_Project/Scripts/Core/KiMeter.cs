namespace Game.Core
{
    // As cargas de Ki dos poderes: o shuriken e o Fūton gastam 1, o Raiton gasta 2 (design, seções 4 e 5). Encher com acertos de espada premia lutar de perto
    // em vez de só atirar.
    public class KiMeter
    {
        public int Max { get; private set; }
        public int HitsPerCharge { get; }
        public int Charges { get; private set; }

        int hits;

        public KiMeter(int max, int hitsPerCharge)
        {
            Max = max;
            HitsPerCharge = hitsPerCharge;
            Charges = max;
        }

        // O equipável muda só o máximo: pôr não enche, e tirar corta o que passar. Assim trocar a Contas de Oração
        // no chão não vira um jeito de encher o Ki (design, seção 4).
        public void SetMax(int max)
        {
            Max = max;
            Charges = System.Math.Min(Charges, Max);
        }

        // O amuleto soma ao máximo e chega cheio.
        public void AddToMax(int amount)
        {
            Max += amount;
            Charges += amount;
        }

        // Recusado sem carga, para quem chama avisar o jogador; a conta não muda.
        public bool TrySpend() => TrySpend(1);

        // Tudo ou nada: o Raiton com 1 carga não sai pela metade.
        public bool TrySpend(int amount)
        {
            if (Charges < amount)
                return false;
            Charges -= amount;
            return true;
        }

        // Com o Ki cheio o acerto se perde: guardado, encheria a carga seguinte logo depois do tiro.
        public void RegisterHit()
        {
            if (Charges >= Max)
            {
                hits = 0;
                return;
            }
            hits++;
            if (hits < HitsPerCharge)
                return;
            hits = 0;
            Charges++;
        }
    }
}
