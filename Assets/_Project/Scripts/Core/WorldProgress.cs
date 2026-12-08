namespace Game.Core
{
    // Em que mundo o ninja está (design, seção 3, "Onde se renasce"): o primeiro cujo chefe ainda vive. Renascer
    // volta ao começo dele, e o chefe vencido continua vencido sem o jogo guardar mais nada.
    public static class WorldProgress
    {
        public static int Current(bool fujinDefeated, bool raijinDefeated) => !fujinDefeated ? 0 : !raijinDefeated ? 1 : 2;
    }
}
