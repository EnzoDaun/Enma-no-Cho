namespace Game.Core
{
    public class Cooldown
    {
        public float Duration { get; }

        // Começa em -infinito para que a recarga nasça pronta, seja qual for o `now` da primeira consulta.
        float readyAt = float.NegativeInfinity;

        public Cooldown(float duration)
        {
            Duration = duration;
        }

        public bool IsReady(float now) => now >= readyAt;

        // Só reinicia a contagem quando o uso é aceito; tentativa recusada não atrasa a próxima.
        public bool TryUse(float now)
        {
            if (!IsReady(now))
                return false;

            readyAt = now + Duration;
            return true;
        }
    }
}
