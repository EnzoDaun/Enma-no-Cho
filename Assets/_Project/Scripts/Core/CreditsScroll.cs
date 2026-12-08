namespace Game.Core
{
    // Os créditos do final sobem da borda de baixo da tela até a última linha sair por cima (design, seção 1): só
    // então o jogo volta ao menu. Tudo em pixels da tela, para a conta não depender do Canvas.
    public class CreditsScroll
    {
        readonly float speed;
        readonly float textHeight;
        readonly float screenHeight;

        public CreditsScroll(float speed, float textHeight, float screenHeight)
        {
            this.speed = speed;
            this.textHeight = textHeight;
            this.screenHeight = screenHeight;
        }

        // Quanto o topo do texto já subiu acima da borda de baixo da tela, depois de `elapsed` segundos.
        public float Rise(float elapsed) => speed * elapsed;

        // Termina quando o texto inteiro passou pela tela: o topo subiu a altura da tela mais a dele.
        public bool Done(float elapsed) => Rise(elapsed) >= screenHeight + textHeight;
    }
}
