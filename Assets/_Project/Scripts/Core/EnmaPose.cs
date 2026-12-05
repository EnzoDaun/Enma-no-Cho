namespace Game.Core
{
    // Quando o Enma do tribunal gesticula (design, seção 7, item 3; NI-05): o falando só enquanto a fala dele entra.
    // Com a fala inteira na tela, a caixa espera o clique, e o Enma gesticulando ali parece continuar falando.
    public static class EnmaPose
    {
        public static bool Talking(bool boxOpen, bool enmaSpeaks, bool textFinished)
        {
            return boxOpen && enmaSpeaks && !textFinished;
        }
    }
}
