using System;
using System.Text;

namespace Game.Core
{
    // Regras do nome do shinobi (design, seção 1). O que a fonte desenha chega por parâmetro:
    // o Core não enxerga a fonte, e o teste usa um conjunto de letras simples.
    public static class PlayerName
    {
        public const string Default = "Shinobi";
        public const int MaxLength = 12;

        public static string Clean(string raw, Predicate<char> drawable)
        {
            if (string.IsNullOrEmpty(raw))
                return Default;

            // Letra sem desenho na fonte apareceria como quadrado vazio na caixa de diálogo.
            var kept = new StringBuilder(raw.Length);
            foreach (char c in raw)
                if (drawable(c))
                    kept.Append(c);

            string name = kept.ToString().Trim();
            // Aparar de novo depois de cortar: o corte pode cair logo depois de um espaço.
            if (name.Length > MaxLength)
                name = name.Substring(0, MaxLength).TrimEnd();

            return name.Length == 0 ? Default : name;
        }
    }
}
