namespace Game.Core
{
    public class ComboCounter
    {
        public int MaxSteps { get; }
        public float Window { get; }
        public int Step { get; private set; }

        float lastHitAt;

        public float Cooldown { get; }

        public ComboCounter(int maxSteps, float window, float cooldown = 0f)
        {
            MaxSteps = maxSteps;
            Window = window;
            Cooldown = cooldown;
        }

        public int Advance(float now)
        {
            // A janela conta de quando o próximo golpe já podia sair, e não do golpe anterior: com a recarga
            // igual à janela (a lança), contada do golpe ela fechava junto com a recarga (design, seção 5).
            var expired = now - (lastHitAt + Cooldown) > Window;
            Step = Step == 0 || Step == MaxSteps || expired ? 1 : Step + 1;
            lastHitAt = now;
            return Step;
        }
    }
}
