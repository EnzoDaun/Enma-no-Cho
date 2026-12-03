namespace Game.Core
{
    // Leitura dos quadros da arte própria (LEIA.txt de arte-propria): os nomes dizem a animação, e o
    // desenho diz onde ficam os pés. Fica fora do editor para ser testável.
    public static class ArtFrames
    {
        // "walk_down_03" é o quadro 03 do "walk_down". Só um sufixo "_" + dois dígitos é número de quadro:
        // sem essa regra estreita, "wind_blade_slash_sheet" perderia o "_sheet".
        public static string Animation(string fileName)
        {
            int n = fileName.Length;
            bool numbered = n > 3 && fileName[n - 3] == '_' && char.IsDigit(fileName[n - 2]) && char.IsDigit(fileName[n - 1]);
            return numbered ? fileName.Substring(0, n - 3) : fileName;
        }

        // Os trechos contínuos de colunas com desenho nas "rows" linhas a partir dos pés, da esquerda para a direita:
        // um colisor por trecho. Olhar só o pé deixa livre o vão do torii, que uma caixa da largura toda fecharia.
        public static System.Collections.Generic.List<(int first, int last)> FootRuns(byte[] alpha, int width, int rows)
        {
            var runs = new System.Collections.Generic.List<(int first, int last)>();
            int bottom = BottomRow(alpha, width);
            if (bottom < 0)
                return runs;
            int height = alpha.Length / width;
            var filled = new bool[width];
            for (int y = bottom; y < bottom + rows && y < height; y++)
                for (int x = 0; x < width; x++)
                    filled[x] |= alpha[y * width + x] > 0;
            for (int x = 0; x < width; x++)
            {
                if (!filled[x])
                    continue;
                int start = x;
                while (x + 1 < width && filled[x + 1])
                    x++;
                runs.Add((start, x));
            }
            return runs;
        }

        // O alfa vem linha a linha de baixo para cima, como o GetPixels32 do Unity. Devolve -1 sem desenho,
        // para quem chama recusar em vez de pôr o pivô no chão da tela.
        public static int BottomRow(byte[] alpha, int width)
        {
            for (int i = 0; i < alpha.Length; i++)
                if (alpha[i] > 0)
                    return i / width;
            return -1;
        }
    }
}
