namespace Game.Core
{
    // Falas de Enma (design, seção 1): abertura na primeira vez, renascimento depois de cada morte.
    public class TribunalLines
    {
        readonly string[] opening;
        readonly string[] rebirth;

        public TribunalLines(string[] opening, string[] rebirth)
        {
            this.opening = opening;
            this.rebirth = rebirth;
        }

        public string[] For(int deaths) => deaths > 0 ? rebirth : opening;
    }
}
