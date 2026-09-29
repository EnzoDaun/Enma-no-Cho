namespace Game.Core
{
    public class ComboCounter
    {
        public int MaxSteps { get; }
        public float Window { get; }
        public int Step { get; private set; }

        float lastHitAt;

        public ComboCounter(int maxSteps, float window)
        {
            MaxSteps = maxSteps;
            Window = window;
        }

        public int Advance(float now)
        {
            var expired = now - lastHitAt > Window;
            Step = Step == 0 || Step == MaxSteps || expired ? 1 : Step + 1;
            lastHitAt = now;
            return Step;
        }
    }
}
