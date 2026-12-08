namespace Game.Core
{
    // Em que mundo o ninja está (design, seção 3, "Onde se renasce"): o primeiro cujo chefe ainda vive. Renascer
    // volta ao começo dele, e o chefe vencido continua vencido sem o jogo guardar mais nada.
    public static class WorldProgress
    {
        public static int Current(bool fujinDefeated, bool raijinDefeated) => !fujinDefeated ? 0 : !raijinDefeated ? 1 : 2;

        // O inverso, para o "Continuar": quem salvou no santuário antes do mundo 2 (contado de 1) já venceu o Fujin.
        public static (bool Fujin, bool Raijin) DefeatedBefore(int world) => (world >= 2, world >= 3);
    }
}
