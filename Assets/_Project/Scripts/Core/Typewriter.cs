using System;

namespace Game.Core
{
    // Texto que entra letra a letra (design, seção 3). O tempo chega por parâmetro, como no Health:
    // o teste controla o relógio e a caixa de diálogo passa o deltaTime.
    public class Typewriter
    {
        public string Text { get; }
        public float CharactersPerSecond { get; }
        public int VisibleCount { get; private set; }
        public string Visible => Text.Substring(0, VisibleCount);
        public bool IsFinished => VisibleCount == Text.Length;

        // O tempo acumula: somar letras inteiras a cada quadro perderia as frações e atrasaria o ritmo.
        float elapsed;

        public Typewriter(string text, float charactersPerSecond)
        {
            Text = text ?? "";
            CharactersPerSecond = charactersPerSecond;
        }

        public void Advance(float deltaTime)
        {
            elapsed += deltaTime;
            // Nunca diminui: depois do clique que completa, o quadro seguinte esconderia o texto de novo.
            int byTime = Math.Min(Text.Length, (int)(elapsed * CharactersPerSecond));
            VisibleCount = Math.Max(VisibleCount, byTime);
        }

        public void Complete() => VisibleCount = Text.Length;
    }
}
