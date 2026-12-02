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
