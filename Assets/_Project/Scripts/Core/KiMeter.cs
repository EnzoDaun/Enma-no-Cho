namespace Game.Core
{
    // As cargas de Ki do shuriken (design, seções 4 e 5). Encher com acertos de espada premia lutar de perto
    // em vez de só atirar.
    public class KiMeter
    {
        public int Max { get; }
        public int HitsPerCharge { get; }
        public int Charges { get; private set; }

        int hits;

        public KiMeter(int max, int hitsPerCharge)
        {
            Max = max;
            HitsPerCharge = hitsPerCharge;
            Charges = max;
        }

        // Recusado sem carga, para quem chama avisar o jogador; a conta não muda.
        public bool TrySpend()
        {
            if (Charges <= 0)
                return false;
            Charges--;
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
