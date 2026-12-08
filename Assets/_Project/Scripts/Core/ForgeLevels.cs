using System.Collections.Generic;

namespace Game.Core
{
    // O ferreiro (design, seção 5): +1 de dano na arma atual por 10 moedas, até 2 níveis. O nível é de cada arma, e não do
    // ninja: a katana largada no chão volta com o nível dela, e a arma nova começa do 0.
    public class ForgeLevels<TWeapon>
    {
        readonly int cost;
        readonly int damagePerLevel;
        readonly int maxLevel;
        readonly Dictionary<TWeapon, int> levels = new Dictionary<TWeapon, int>();

        public ForgeLevels(int cost, int damagePerLevel, int maxLevel)
        {
            this.cost = cost;
            this.damagePerLevel = damagePerLevel;
            this.maxLevel = maxLevel;
        }

        public int Cost => cost;
        public int MaxLevel => maxLevel;

        public int Level(TWeapon weapon) => levels.TryGetValue(weapon, out int level) ? level : 0;

        // Verdadeiro quando forjou; sem moedas ou no máximo, nada muda.
        public bool TryForge(TWeapon weapon, Wallet wallet)
        {
            // O máximo vem antes do pagamento: no nível 2, as moedas ficam no bolso.
            int level = Level(weapon);
            if (level >= maxLevel || !wallet.TrySpend(cost))
                return false;
            levels[weapon] = level + 1;
            return true;
        }

        // O dano da arma com o ferreiro.
        public int Damage(TWeapon weapon, int baseDamage) => baseDamage + Level(weapon) * damagePerLevel;
    }
}
