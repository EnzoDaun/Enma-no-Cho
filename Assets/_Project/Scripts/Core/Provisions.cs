namespace Game.Core
{
    // Os onigiris do ninja (design, seções 4 e 5).
    public class Provisions
    {
        public int Max { get; }
        public int HealAmount { get; }
        public int Count { get; private set; }

        public Provisions(int max, int healAmount)
        {
            Max = max;
            HealAmount = healAmount;
            Count = max;
        }

        // A mesma consulta vale no começo e no fim da comida: se a vida encher no meio, nada é gasto.
        // Com vida cheia, apertar o Q sem querer não pode desperdiçar comida.
        public bool CanEat(int currentHealth, int maxHealth) => Count > 0 && currentHealth < maxHealth;

        // Gasta 1 e diz quanto cura; recusado, devolve 0 e não muda nada.
        public int Eat(int currentHealth, int maxHealth)
        {
            if (!CanEat(currentHealth, maxHealth))
                return 0;
            Count--;
            return HealAmount;
        }

        // O altar do santuário enche os onigiris; renascer recarrega a cena e recria a conta cheia.
        public void Refill() => Count = Max;
    }
}
