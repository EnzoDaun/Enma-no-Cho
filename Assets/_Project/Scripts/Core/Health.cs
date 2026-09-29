using System;

namespace Game.Core
{
    public class Health
    {
        public event Action Died;

        public int Max { get; }
        public int Current { get; private set; }
        public bool IsDead => Current == 0;

        readonly float invulnerabilityDuration;
        // Começa em -infinito para que o primeiro golpe sempre conte, seja qual for o `now`.
        float invulnerableUntil = float.NegativeInfinity;

        public Health(int max, float invulnerabilityDuration = 0f)
        {
            Max = max;
            Current = max;
            this.invulnerabilityDuration = invulnerabilityDuration;
        }

        // O tempo entra como parâmetro, e não pelo `Time` do Unity, para que o teste controle o relógio.
        public void TakeDamage(int amount, float now)
        {
            if (IsDead || now < invulnerableUntil)
                return;

            Current = Math.Max(0, Current - amount);
            invulnerableUntil = now + invulnerabilityDuration;

            if (IsDead)
                Died?.Invoke();
        }

        public void Heal(int amount)
        {
            Current = Math.Min(Max, Current + amount);
        }
    }
}
