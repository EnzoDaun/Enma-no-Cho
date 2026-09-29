using System;

namespace Game.Core
{
    public class BossPhaseTracker
    {
        public event Action EnteredPhaseTwo;

        public int MaxHealth { get; }
        public float PhaseTwoThreshold { get; }
        public int Phase { get; private set; } = 1;

        public BossPhaseTracker(int maxHealth, float phaseTwoThreshold)
        {
            MaxHealth = maxHealth;
            PhaseTwoThreshold = phaseTwoThreshold;
        }

        // A fase só avança: o Oni não volta para a fase 1 nem se for curado, e o evento não repete.
        public void ReportHealth(int currentHealth)
        {
            if (Phase == 2 || currentHealth > MaxHealth * PhaseTwoThreshold)
                return;

            Phase = 2;
            EnteredPhaseTwo?.Invoke();
        }
    }
}
