namespace Game.Core
{
    // O aviso e o golpe dos inimigos comuns (design, seção 6): o corpo pisca pelo tempo do aviso, o golpe sai uma
    // vez quando ele acaba, e depois vem a recuperação, que é a janela para o ninja atacar. O tempo entra como
    // parâmetro, para o teste controlar o relógio.
    public class WindupCycle
    {
        readonly float windup, recover;
        bool pending;
        float windupStartedAt;
        float recoverEndsAt = float.NegativeInfinity;

        public WindupCycle(float windup, float recover)
        {
            this.windup = windup;
            this.recover = recover;
        }

        public bool Busy(float now) => pending || now < recoverEndsAt;

        public bool InWindup(float now) => pending && now < windupStartedAt + windup;

        // Ocupado, o pedido é ignorado: o aviso não recomeça no meio de outro nem na janela do ninja.
        public void Begin(float now)
        {
            if (Busy(now))
                return;
            pending = true;
            windupStartedAt = now;
        }

        // Quando o golpe começa (o tanque, o explosivo): com o ninja ao alcance e o inimigo livre.
        public bool TryBegin(float now, float distance, float reach)
        {
            if (distance > reach || Busy(now))
                return false;
            Begin(now);
            return true;
        }

        // Verdadeiro uma vez, quando o aviso acaba; a recuperação conta de quando o golpe saiu.
        public bool TryStrike(float now)
        {
            if (!pending || now < windupStartedAt + windup)
                return false;
            pending = false;
            recoverEndsAt = now + recover;
            return true;
        }

        // Aceso no primeiro intervalo do aviso, apagado no seguinte, e assim até ele acabar.
        public bool Lit(float now, float blinkInterval) =>
            InWindup(now) && (now - windupStartedAt) % (blinkInterval * 2f) < blinkInterval;
    }
}
