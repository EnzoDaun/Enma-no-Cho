namespace Game.Core
{
    public enum PowerLesson { None, Futon, Raiton }

    public enum AttackPower { Shuriken, Raiton }

    // O que o mestre do santuário já ensinou e o que vai no botão direito (design, seção 4): o Fūton depois do Fujin,
    // o Raiton depois do Raijin, e a troca entre o shuriken e o Raiton só com ele.
    public class PowerBook
    {
        public bool FutonKnown { get; private set; }
        public bool RaitonKnown { get; private set; }
        public AttackPower Attack { get; private set; } = AttackPower.Shuriken;

        // Um poder por conversa, o do primeiro guardião: quem volta depois dos dois aprende o vento antes do trovão.
        public PowerLesson NextLesson(bool fujinDefeated, bool raijinDefeated)
        {
            if (fujinDefeated && !FutonKnown)
                return PowerLesson.Futon;
            if (raijinDefeated && !RaitonKnown)
                return PowerLesson.Raiton;
            return PowerLesson.None;
        }

        public void Learn(PowerLesson lesson)
        {
            if (lesson == PowerLesson.Futon)
                FutonKnown = true;
            else if (lesson == PowerLesson.Raiton)
                RaitonKnown = true;
        }

        // Recusado o Raiton que o mestre ainda não ensinou; o shuriken vale sempre.
        public bool TryChoose(AttackPower power)
        {
            if (power == AttackPower.Raiton && !RaitonKnown)
                return false;
            Attack = power;
            return true;
        }
    }
}
