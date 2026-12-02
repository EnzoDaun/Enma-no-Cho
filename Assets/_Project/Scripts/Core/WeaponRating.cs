using System;
using System.Collections.Generic;

namespace Game.Core
{
    public enum WeaponStat { Damage, Reach, Speed, Area }

    // As quatro notas de 1 a 5 de uma arma (design, seção 4).
    public struct WeaponScores
    {
        public int Damage;
        public int Reach;
        public int Speed;
        public int Area;
    }

    // Uma nota que muda de uma arma para outra, com o sinal: +3 é a arma do chão melhor que a da mão.
    public struct StatChange
    {
        public WeaponStat Stat;
        public int Delta;
    }

    // As notas saem dos números da arma, e não ficam gravadas à parte: uma nota escrita no asset ficaria
    // errada no primeiro ajuste (design, seção 4). As faixas são as da seção 5: a régua, e não a arma.
    public static class WeaponRating
    {
        // Os alcances contam do meio do corpo do ninja de 32 px, e a régua acompanha esse tamanho: com a régua do
        // ninja de 16 px, a katana e o sai subiriam de nota sem nenhuma arma mudar em relação às outras.
        const double MinReach = 1.0, MaxReach = 2.2;
        // Golpes por segundo = 1 ÷ recarga.
        const double MinHitsPerSecond = 2.0, MaxHitsPerSecond = 6.0;
        const double MinArc = 30.0, MaxArc = 180.0;

        public static WeaponScores Rate(int damage, float reach, float cooldown, bool strip, float arcDegrees)
        {
            return new WeaponScores
            {
                Damage = Clamp(damage),
                Reach = Score(reach, MinReach, MaxReach),
                Speed = Score(1.0 / cooldown, MinHitsPerSecond, MaxHitsPerSecond),
                // A faixa da lança vale 1: o arco gravado nela não é usado no golpe.
                Area = strip ? 1 : Score(arcDegrees, MinArc, MaxArc),
            };
        }

        // Na ordem Dano, Alcance, Velocidade, Área, só as que mudam; vazia é "igual".
        public static List<StatChange> Difference(WeaponScores held, WeaponScores other)
        {
            var changes = new List<StatChange>();
            Add(changes, WeaponStat.Damage, other.Damage - held.Damage);
            Add(changes, WeaponStat.Reach, other.Reach - held.Reach);
            Add(changes, WeaponStat.Speed, other.Speed - held.Speed);
            Add(changes, WeaponStat.Area, other.Area - held.Area);
            return changes;
        }

        // Linear entre as pontas (1 e 5). O ,5 sobe: o Math.Round padrão arredonda para o par, e 2,5 viraria 2.
        static int Score(double value, double low, double high) =>
            Clamp((int)Math.Floor(1.0 + 4.0 * (value - low) / (high - low) + 0.5));

        static int Clamp(int score) => Math.Max(1, Math.Min(5, score));

        static void Add(List<StatChange> changes, WeaponStat stat, int delta)
        {
            if (delta != 0)
                changes.Add(new StatChange { Stat = stat, Delta = delta });
        }
    }
}
